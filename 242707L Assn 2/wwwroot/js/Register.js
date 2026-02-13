(function () {
    const pwd = document.getElementById('Input_Password');
    const meter = document.getElementById('pwdMeter');
    const strengthText = document.getElementById('pwdStrengthText');
    const percentText = document.getElementById('pwdPercent');

    const cLength = document.getElementById('cLength');
    const cLower = document.getElementById('cLower');
    const cUpper = document.getElementById('cUpper');
    const cNumber = document.getElementById('cNumber');
    const cSpecial = document.getElementById('cSpecial');

    function scorePassword(value) {
        if (!value) return 0;
        let score = 0;
        score += Math.min(40, value.length * 2);
        if (/[a-z]/.test(value)) score += 15;
        if (/[A-Z]/.test(value)) score += 15;
        if (/\d/.test(value)) score += 15;
        if (/[!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?]/.test(value)) score += 15;
        return Math.min(100, Math.round(score));
    }

    function updateCriteria(value) {
        cLength.classList.toggle('text-success', value.length >= 12);
        cLength.classList.toggle('text-muted', value.length < 12);

        cLower.classList.toggle('text-success', /[a-z]/.test(value));
        cLower.classList.toggle('text-muted', !/[a-z]/.test(value));

        cUpper.classList.toggle('text-success', /[A-Z]/.test(value));
        cUpper.classList.toggle('text-muted', !/[A-Z]/.test(value));

        cNumber.classList.toggle('text-success', /\d/.test(value));
        cNumber.classList.toggle('text-muted', !/\d/.test(value));

        cSpecial.classList.toggle('text-success', /[!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?]/.test(value));
        cSpecial.classList.toggle('text-muted', !/[!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?]/.test(value));
    }

    function updateMeter(value) {
        const s = scorePassword(value);
        if (meter) { meter.style.width = s + '%'; meter.setAttribute('aria-valuenow', s); }
        if (percentText) percentText.textContent = s + '%';
        if (meter) meter.classList.remove('bg-danger', 'bg-warning', 'bg-success');
        if (s < 40) {
            if (meter) meter.classList.add('bg-danger');
            if (strengthText) { strengthText.textContent = 'Weak'; strengthText.className = 'fw-bold text-danger'; }
        } else if (s < 80) {
            if (meter) meter.classList.add('bg-warning');
            if (strengthText) { strengthText.textContent = 'Moderate'; strengthText.className = 'fw-bold text-warning'; }
        } else {
            if (meter) meter.classList.add('bg-success');
            if (strengthText) { strengthText.textContent = 'Strong'; strengthText.className = 'fw-bold text-success'; }
        }
    }

    pwd && pwd.addEventListener('input', function (e) {
        const v = e.target.value;
        updateCriteria(v);
        updateMeter(v);
    });

    if (pwd && pwd.value) { updateCriteria(pwd.value); updateMeter(pwd.value); }
})();
