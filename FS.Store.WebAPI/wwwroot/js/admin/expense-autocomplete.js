
$(function () {
    const input = $('#Description');
    const suggestions = $('#DescriptionSuggestions');

    const values = [
        'Almoço',
        'Açaí',
        'Café da manhã',
        'Café da tarde',
        'Doce',
        'Lanche',
        'Sorvete',
    ];

    let selectedIndex = -1;

    function closeSuggestions() {
        suggestions.hide().empty();
        selectedIndex = -1;
    }

    function selectOption(index) {
        const options = suggestions.find('.list-group-item');

        if (!options.length) return;

        selectedIndex = Math.max(0, Math.min(index, options.length - 1));

        options.removeClass('active');
        options.eq(selectedIndex).addClass('active');
    }

    function confirmSelection() {
        const options = suggestions.find('.list-group-item');

        if (selectedIndex < 0 || selectedIndex >= options.length)
            return false;

        input.val(options.eq(selectedIndex).text());
        closeSuggestions();

        return true;
    }

    input.on('input', function () {
        const term = $(this).val().trim().toLowerCase();

        suggestions.empty();
        selectedIndex = -1;

        if (!term) {
            suggestions.hide();
            return;
        }

        const results = values.filter(value =>
            value.toLowerCase().includes(term)
        );

        if (!results.length) {
            suggestions.hide();
            return;
        }

        results.forEach(value => {
            const option = $('<button type="button" class="list-group-item list-group-item-action"></button>');
            option.text(value);

            option.on('mouseenter', function () {
                selectOption($(this).index());
            });

            option.on('click', function () {
                input.val(value);
                closeSuggestions();
            });

            suggestions.append(option);
        });

        suggestions.show();
    });

    input.on('keydown', function (e) {
        const options = suggestions.find('.list-group-item');

        if (e.key === 'ArrowDown' && options.length) {
            e.preventDefault();

            if (!suggestions.is(':visible')) {
                suggestions.show();
                selectOption(0);
            } else {
                selectOption(selectedIndex + 1);
            }
        }

        if (e.key === 'ArrowUp' && options.length) {
            e.preventDefault();

            selectOption(selectedIndex <= 0 ? options.length - 1 : selectedIndex - 1);
        }

        if (e.key === 'Enter' && suggestions.is(':visible') && selectedIndex >= 0) {
            e.preventDefault();
            confirmSelection();
        }

        if (e.key === 'Escape') {
            closeSuggestions();
        }
    });

    $(document).on('click', function (e) {
        if (!$(e.target).closest('#Description, #DescriptionSuggestions').length)
            closeSuggestions();
    });
});
