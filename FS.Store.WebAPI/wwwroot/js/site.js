$(function () {

    const privacyKey = 'FSStore_HideMoney';
    const toggleButton = $('#toggleMoneyPrivacy');

    function updateButton(hidden) {
        const button = $('#toggleMoneyPrivacy');

        button.find('span').text(hidden ? 'Exibir Valores' : 'Ocultar Valores');

        $('#moneyPrivacyDescription').text(
            hidden ? 'Seus valores estão ocultos.' : 'Seus valores estão sendo exibidos.'
        ).toggleClass('bg-warning text-dark', hidden).toggleClass('bg-danger text-white', !hidden);;

        button
            .toggleClass('btn-danger', hidden)
            .toggleClass('btn-warning', !hidden);

        button.find('i')
            .toggleClass('bi-eye', hidden)
            .toggleClass('bi-eye-slash', !hidden);
    }

    function setInputVisibility(input, icon, hidden) {
        input.attr('type', hidden ? 'password' : 'text');

        icon.toggleClass('bi-eye', !hidden);
        icon.toggleClass('bi-eye-slash', hidden);

        icon.attr('title', hidden ? 'Mostrar valor' : 'Ocultar valor');
    }

    function setGlobalVisibility(hidden) {
        $('.hide-money').each(function () {
            const icon = $(this);
            const input = icon.closest('.input-group').find('input');

            setInputVisibility(input, icon, hidden);
        });

        localStorage.setItem(privacyKey, hidden ? 'true' : 'false');
        updateButton(hidden);
    }

    // Aplica a preferência ao carregar a página.
    const hidden = localStorage.getItem(privacyKey) === 'true';

    $('.hide-money').each(function () {
        const icon = $(this);
        const input = icon.closest('.input-group').find('input');

        setInputVisibility(input, icon, hidden);
    });

    updateButton(hidden);

    // Controle individual.
    $(document).on('click', '.hide-money', function () {

        const icon = $(this);
        const input = icon.closest('.input-group').find('input');

        const newState = input.attr('type') !== 'password';

        setInputVisibility(input, icon, newState);

        localStorage.setItem(privacyKey, newState ? 'true' : 'false');
        updateButton(newState);
    });

    // Controle global.
    toggleButton.on('click', function () {
        const currentState = localStorage.getItem(privacyKey) === 'true';

        setGlobalVisibility(!currentState);
    });

});