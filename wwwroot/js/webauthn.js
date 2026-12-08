// Browser-side WebAuthn/FIDO2 ceremony runner, invoked via JS interop from
// Auth/WebAuthnInterop.cs. Converts the server's base64url-encoded fields to
// ArrayBuffers before calling navigator.credentials.create()/.get(), then converts
// the browser's ArrayBuffer response back to the exact base64url JSON shape
// Fido2NetLib's AuthenticatorAttestationRawResponse/AuthenticatorAssertionRawResponse
// deserialize (id/rawId/response.attestationObject/response.clientDataJSON for
// registration; id/rawId/response.authenticatorData/response.signature/
// response.clientDataJSON/response.userHandle for assertion).

function base64UrlToArrayBuffer(base64Url) {
    const padded = base64Url.replace(/-/g, '+').replace(/_/g, '/');
    const padding = padded.length % 4 === 0 ? '' : '='.repeat(4 - (padded.length % 4));
    const binary = atob(padded + padding);
    const bytes = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) {
        bytes[i] = binary.charCodeAt(i);
    }
    return bytes.buffer;
}

function arrayBufferToBase64Url(buffer) {
    const bytes = new Uint8Array(buffer);
    let binary = '';
    for (let i = 0; i < bytes.byteLength; i++) {
        binary += String.fromCharCode(bytes[i]);
    }
    return btoa(binary).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function decodeCredentialCreateOptions(optionsJson) {
    const options = JSON.parse(optionsJson);
    options.challenge = base64UrlToArrayBuffer(options.challenge);
    options.user.id = base64UrlToArrayBuffer(options.user.id);
    if (options.excludeCredentials) {
        for (const credential of options.excludeCredentials) {
            credential.id = base64UrlToArrayBuffer(credential.id);
        }
    }
    return options;
}

function decodeCredentialRequestOptions(optionsJson) {
    const options = JSON.parse(optionsJson);
    options.challenge = base64UrlToArrayBuffer(options.challenge);
    if (options.allowCredentials) {
        for (const credential of options.allowCredentials) {
            credential.id = base64UrlToArrayBuffer(credential.id);
        }
    }
    return options;
}

window.crossLedgerWebAuthn = {
    isSupported: function () {
        return !!(window.PublicKeyCredential && navigator.credentials);
    },

    register: async function (optionsJson) {
        const publicKey = decodeCredentialCreateOptions(optionsJson);
        const credential = await navigator.credentials.create({ publicKey });

        return JSON.stringify({
            id: credential.id,
            rawId: arrayBufferToBase64Url(credential.rawId),
            type: credential.type,
            response: {
                attestationObject: arrayBufferToBase64Url(credential.response.attestationObject),
                clientDataJSON: arrayBufferToBase64Url(credential.response.clientDataJSON),
            },
        });
    },

    authenticate: async function (optionsJson) {
        const publicKey = decodeCredentialRequestOptions(optionsJson);
        const credential = await navigator.credentials.get({ publicKey });

        return JSON.stringify({
            id: credential.id,
            rawId: arrayBufferToBase64Url(credential.rawId),
            type: credential.type,
            response: {
                authenticatorData: arrayBufferToBase64Url(credential.response.authenticatorData),
                signature: arrayBufferToBase64Url(credential.response.signature),
                clientDataJSON: arrayBufferToBase64Url(credential.response.clientDataJSON),
                userHandle: credential.response.userHandle ? arrayBufferToBase64Url(credential.response.userHandle) : null,
            },
        });
    },
};
