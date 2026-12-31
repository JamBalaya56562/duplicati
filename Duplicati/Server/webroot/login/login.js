document.addEventListener('DOMContentLoaded', function() {
    var processing = false;
    
    document.getElementById('no-js-warning').style.display = 'none';

    // Posts the body as JSON and resolves with the parsed reply, or rejects with the error text
    function postJson(url, body) {
        return fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: body === undefined ? undefined : JSON.stringify(body)
        })
        .catch(function() {
            throw 'error';
        })
        .then(function(response) {
            return response.json()
                .catch(function() { return null; })
                .then(function(data) {
                    if (response.ok)
                        return data || {};
                    throw (data && data.Error) || response.statusText;
                });
        });
    }

    // The error the server gives when two-factor authentication is on and the login has no code
    var TOTP_REQUIRED = 'A two-factor code is required';
    var totpInput = document.getElementById('login-totp');
    var totpShown = false;

    function showTotp() {
        totpShown = true;
        document.querySelectorAll('.login-totp').forEach(function(el) { el.hidden = false; });
    }

    // Shows the field up front when the server says it wants a code. A server that does not say so still asks at the login
    postJson('./api/v1/auth/status').then(function(data) {
        if (data.totpRequired)
            showTotp();
    }, function() { });

    document.getElementById('login-form').addEventListener('submit', function(e) {
        e.preventDefault();

        if (processing)
            return;

        processing = true;

        var login = {'Password': document.getElementById('login-password').value, 'RememberMe': true };
        if (totpShown && totpInput.value.trim() !== '')
            login.TotpCode = totpInput.value.trim();

        postJson('./api/v1/auth/login', login)
        .then(function(data) {
            if (data.RefreshNonce)
                localStorage.setItem('v1:persist:duplicati:refreshNonce', data.RefreshNonce);
            window.location = './';
        }, function(txt) {
            processing = false;
            if (txt === TOTP_REQUIRED) {
                // Not a failed login yet: the password stays, and the code is asked for
                showTotp();
                totpInput.focus();
                return;
            }

            alert('Login failed: ' + txt);
        });
    });
});