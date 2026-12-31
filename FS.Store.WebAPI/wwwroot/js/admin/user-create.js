
document.addEventListener('DOMContentLoaded', function () {
    const form = document.getElementById('createUserForm');
    const emailInput = document.getElementById('Email');
    const checkButton = document.getElementById('checkEmailButton');
    const feedback = document.getElementById('emailFeedback');

    const newUserSection = document.getElementById('newUserSection');
    const accessSection = document.getElementById('accessSection');

    const modal = new bootstrap.Modal(
        document.getElementById('confirmCreateModal')
    );

    let verifiedEmail = null;
    let isExistingUser = false;

    function resetVerification() {
        verifiedEmail = null;

        newUserSection.classList.add('d-none');
        accessSection.classList.add('d-none');

        document.getElementById('Password').value = '';
        document.getElementById('RoleId').value = '';

        feedback.innerHTML = '';
    }

    emailInput.addEventListener('input', resetVerification);

    checkButton.addEventListener('click', async function () {
        if (!$(emailInput).valid()) {
            emailInput.focus();
            return;
        }

        const email = emailInput.value.trim();

        console.log(email);
        checkButton.disabled = true;
        checkButton.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span> Consultando...';

        try {
            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            ).value;

            const response = await fetch('/api/user/checkEmail', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': token
                },
                body: JSON.stringify({ email })
            });

            const data = await response.json();

            console.log(data);
            console.log(data.message);
            console.log(data.message.length);

            if (!response.ok) {

                throw new Error(data?.message || 'Não foi possível consultar o e-mail.');
            }

            console.log(data.data.exists);

            isExistingUser = data.data.exists;
            verifiedEmail = email;

            if (!isExistingUser) {
                newUserSection.classList.remove('d-none');
            }

            accessSection.classList.remove('d-none');

            feedback.innerHTML = isExistingUser
                ? ''
                : '<div class="text-primary small"><i class="bi bi-info-circle me-1"></i> Novo usuário. Informe os dados para criação da conta.</div>';

        } catch (error) {
            verifiedEmail = null;
            feedback.innerHTML = '<div class="text-danger small"><i class="bi bi-exclamation-circle me-1"></i>' + error.message + '</div>';
        } finally {
            checkButton.disabled = false;
            checkButton.innerHTML = '<i class="bi bi-arrow-right-circle me-1"></i> Continuar';
        }
    });

    document.getElementById('togglePassword').addEventListener('click', function () {
        const input = document.getElementById('Password');
        const icon = this.querySelector('i');

        input.type = input.type === 'password' ? 'text' : 'password';
        icon.classList.toggle('bi-eye');
        icon.classList.toggle('bi-eye-slash');
    });

    document.getElementById('confirmCreateButton').addEventListener('click', function () {
        if (!$(form).valid()) return;

        if (verifiedEmail !== emailInput.value.trim()) {
            resetVerification();
            modal.hide();
            return;
        }

        form.submit();
    });

    window.showCreateUserConfirmation = function () {
        if (!verifiedEmail || verifiedEmail !== emailInput.value.trim()) {
            alert('Informe e verifique o e-mail antes de continuar.');
            emailInput.focus();
            return;
        }

        if (!$(form).valid()) {
            form.querySelector(':invalid')?.focus();
            return;
        }

        modal.show();
    };
});