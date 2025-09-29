$(document).ready(function () {
    // Функция для применения настроек из локального хранилища
    function applySettings() {
        const settings = JSON.parse(localStorage.getItem('accessibilitySettings')) || {};
        $('body').removeClass(
            'large-text high-contrast high-contrast1 high-contrast2 color-images no-images black-and-white-images'
        );
        if (settings.largeText) $('body').addClass('large-text');
        if (settings.highContrast) $('body').addClass('high-contrast');
        if (settings.highContrast1) $('body').addClass('high-contrast1');
        if (settings.highContrast2) $('body').addClass('high-contrast2');
        if (settings.colorImages) $('body').addClass('color-images');
        if (settings.noImages) $('body').addClass('no-images');
        if (settings.blackAndWhiteImages) $('body').addClass('black-and-white-images');

        // Оставляем панель видимой, если она была активна
        if (settings.panelVisible) {
            $('#top-banner').removeClass('hidden').css('transform', 'translateY(0)');
            $('body').addClass('banner-visible');
        }
    }

    // Применяем настройки при загрузке страницы
    applySettings();

    // Сохранение настроек в локальное хранилище
    function saveSettings() {
        const settings = {
            largeText: $('body').hasClass('large-text'),
            highContrast: $('body').hasClass('high-contrast'),
            highContrast1: $('body').hasClass('high-contrast1'),
            highContrast2: $('body').hasClass('high-contrast2'),
            colorImages: $('body').hasClass('color-images'),
            noImages: $('body').hasClass('no-images'),
            blackAndWhiteImages: $('body').hasClass('black-and-white-images'),
            panelVisible: $('#top-banner').is(':visible'),
        };
        localStorage.setItem('accessibilitySettings', JSON.stringify(settings));
    }

    // Открытие и закрытие панели
    $('#open-banner').on('click', function () {
        $('#top-banner').removeClass('hidden').css('transform', 'translateY(0)');
        $('body').addClass('banner-visible');
        saveSettings();
    });

    $('#close-banner').on('click', function () {
        $('#top-banner').addClass('hidden').css('transform', 'translateY(-100%)');
        $('body').removeClass('banner-visible');
        saveSettings();
    });

    // Добавляем события на кнопки
    $('#increase-font').click(function () {
        $('body, .filter-form, .search-form').addClass('large-text');
        saveSettings();
    });

    $('#decrease-font').click(function () {
        $('body, .filter-form, .search-form').removeClass('large-text');
        saveSettings();
    });


    $('#high-contrast').click(function () {
        $('body').toggleClass('high-contrast');
        saveSettings();
    });

    $('#high-contrast1').click(function () {
        $('body').toggleClass('high-contrast1');
        saveSettings();
    });

    $('#high-contrast2').click(function () {
        $('body').toggleClass('high-contrast2');
        saveSettings();
    });

    $('#enable-color-images').click(function () {
        $('body').removeClass('no-images black-and-white-images').addClass('color-images');
        saveSettings();
    });

    $('#disable-images').click(function () {
        $('body').removeClass('color-images black-and-white-images').addClass('no-images');
        $('img').not('.icon').addClass('hidden'); // Скрываем только изображения, кроме иконок
        saveSettings();
    });

    $('#enable-color-images').click(function () {
        $('body').removeClass('no-images black-and-white-images').addClass('color-images');
        $('img').removeClass('hidden'); // Показываем все изображения
        saveSettings();
    });


    $('#black-and-white-images').click(function () {
        $('body').removeClass('color-images no-images').addClass('black-and-white-images');
        saveSettings();
    });

    // Сброс настроек
    $('#reset-settings').click(function () {
        $('body').removeClass(
            'large-text high-contrast high-contrast1 high-contrast2 color-images no-images black-and-white-images'
        );
        $('img').removeClass('hidden'); // Возвращаем изображения
        localStorage.removeItem('accessibilitySettings'); // Удаляем настройки из хранилища
        window.speechSynthesis.cancel(); // Останавливаем синтез речи
        $('#top-banner').removeClass('hidden').css('transform', 'translateY(0)'); // Убедимся, что панель активна
    });

    $(document).ready(function () {
        let speechSynthesis = window.speechSynthesis;
        let utterance = null;

        // Функция для синтеза речи
        function speakText() {
            if (utterance) {
                speechSynthesis.cancel(); // Остановить, если уже говорит
            }

            let textToRead = $('main').text().trim(); // Читаем только основной контент
            if (textToRead.length === 0) return;

            utterance = new SpeechSynthesisUtterance(textToRead);
            utterance.lang = 'ru-RU'; // Русский язык
            utterance.rate = 1; // Скорость речи
            utterance.pitch = 1; // Высота голоса

            speechSynthesis.speak(utterance);
        }

        // Включение синтеза речи
        $('#enable-speech').click(function () {
            speakText();
        });

        // Остановка синтеза речи
        $('#disable-speech').click(function () {
            speechSynthesis.cancel();
        });

        // Остановка речи при обновлении страницы
        $(window).on('beforeunload', function () {
            speechSynthesis.cancel();
        });
    });



});
