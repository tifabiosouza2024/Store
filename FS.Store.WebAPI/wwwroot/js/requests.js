const httpRequest = ({
    url,
    method = 'GET',
    data = null,
    contentType = 'application/json',
    dataType = 'json',
    headers = {},
    success = null,
    error = null,
    complete = null
}) => {
              console.log('chegou aqui')
    return $.ajax({
        url: url,
        type: method,
        data: data == null ? null :
            contentType === 'application/json'
                ? JSON.stringify(data)
                : data,

        contentType: contentType,
        dataType: dataType,
        headers: headers,

        success: function (response) {
            if (typeof success === 'function')
                success(response);
        },

        error: function (xhr, status, err) {
            if (typeof error === 'function')
                error(xhr, status, err);
            else
                console.error('Erro na requisição:', xhr);
        },

        complete: function (xhr, status) {
            if (typeof complete === 'function')
                complete(xhr, status);
        }
    });
};