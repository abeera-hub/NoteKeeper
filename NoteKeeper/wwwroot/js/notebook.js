
$(document).ready(function () {

    loadNotebooks();

    // Show create notebook form
    $('#showFormButton').click(function () {
        resetForm();

        $('#formHeading').text('Create New Notebook');
        $('#saveButton').text('Create Notebook');
        $('#notebookFormContainer').slideDown();

        $('html, body').animate({
            scrollTop: $('#notebookFormContainer').offset().top - 30
        }, 300);
    });

    // Load notebooks
    function loadNotebooks() {

        $.ajax({
            url: '/Notebook/GetAll',
            type: 'GET',
            dataType: 'json',

            success: function (data) {

                $('#notebookList').empty();

                data = data || [];

                $('#notebookCount').text(data.length);

                if (data.length === 0) {
                    $('#notebookList').html(
                        '<div class="col-12">' +
                        '<div class="card border-0 shadow-sm p-5 text-center">' +
                        '<h4>No notebooks yet</h4>' +
                        '<p class="text-muted">Create your first notebook to get started.</p>' +
                        '</div></div>'
                    );
                    return;
                }

                $.each(data, function (index, notebook) {

                    let card = $('<div>').addClass('col-md-6 col-lg-4');

                    let content = $('<div>').addClass(
                        'card notebook-card border-0 shadow-sm h-100'
                    );

                    let body = $('<div>').addClass('card-body p-4');

                    $('<div>')
                        .addClass('notebook-icon mb-3')
                        .text('📒')
                        .appendTo(body);

                    $('<h5>')
                        .addClass('fw-bold')
                        .text(notebook.title)
                        .appendTo(body);

                    $('<p>')
                        .addClass('text-muted')
                        .text(notebook.description || 'No description')
                        .appendTo(body);

                    $('<div>')
                        .addClass('text-primary fw-semibold mt-3')
                        .text('Open Notebook →')
                        .appendTo(body);

                    let actions = $('<div>').addClass(
                        'notebook-actions d-flex gap-2 mt-3'
                    );

                    $('<button>')
                        .attr('type', 'button')
                        .text('Edit')
                        .addClass('btn btn-outline-primary btn-sm')
                        .on('click', function (e) {
                            e.stopPropagation();
                            editNotebook(notebook);
                        })
                        .appendTo(actions);

                    $('<button>')
                        .attr('type', 'button')
                        .text('Delete')
                        .addClass('btn btn-outline-danger btn-sm')
                        .on('click', function (e) {
                            e.stopPropagation();
                            deleteNotebook(notebook.id);
                        })
                        .appendTo(actions);

                    body.append(actions);
                    content.append(body);

                    content.on('click', function () {
                        window.location.href =
                            '/Notes/ByNotebook?notebookId=' + notebook.id;
                    });

                    card.append(content);
                    $('#notebookList').append(card);
                });
            },

            error: function (xhr) {
                showMessage(
                    getErrorMessage(xhr, 'Unable to load notebooks.'),
                    'danger'
                );
            }
        });
    }

    // Create or update notebook
    $('#notebookForm').submit(function (e) {

        e.preventDefault();

        let button = $('#saveButton');

        if (button.prop('disabled')) {
            return;
        }

        let id = $('#notebookId').val();

        let url = id == 0
            ? '/Notebook/Create'
            : '/Notebook/Update';

        let formData = $(this).serialize();

        button.prop('disabled', true).text('Saving...');

        $.ajax({
            url: url,
            type: 'POST',
            data: formData,
            dataType: 'json',
            timeout: 20000,

            success: function (response) {

                showMessage(
                    id == 0
                        ? 'Notebook created successfully!'
                        : 'Notebook updated successfully!',
                    'success'
                );

                resetForm();
                loadNotebooks();
            },

            error: function (xhr, status) {

                let message = status === 'timeout'
                    ? 'Request timed out. Please try again.'
                    : getErrorMessage(xhr, 'Unable to save notebook.');

                showMessage(message, 'danger');
            },

            complete: function () {
                button.prop('disabled', false);
                button.text(
                    $('#notebookId').val() == 0
                        ? 'Create Notebook'
                        : 'Update Notebook'
                );
            }
        });
    });

    // Edit notebook
    function editNotebook(notebook) {

        $('#notebookId').val(notebook.id);
        $('#title').val(notebook.title);
        $('#description').val(notebook.description);

        $('#formHeading').text('Edit Notebook');
        $('#saveButton').text('Update Notebook');
        $('#notebookFormContainer').slideDown();

        $('html, body').animate({
            scrollTop: $('#notebookFormContainer').offset().top - 30
        }, 300);
    }

    // Delete notebook
    function deleteNotebook(id) {

        if (!confirm('Are you sure you want to delete this notebook?')) {
            return;
        }

        let token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/Notebook/Delete',
            type: 'POST',

            data: {
                id: id,
                __RequestVerificationToken: token
            },

            success: function () {

                showMessage(
                    'Notebook deleted successfully!',
                    'success'
                );

                loadNotebooks();
            },

            error: function (xhr) {
                showMessage(
                    getErrorMessage(xhr, 'Unable to delete notebook.'),
                    'danger'
                );
            }
        });
    }

    // Cancel form
    $('#cancelButton').click(function () {
        resetForm();
    });

    // Reset form
    function resetForm() {

        $('#notebookForm')[0].reset();

        $('#notebookId').val(0);

        $('#formHeading').text('Create New Notebook');

        $('#saveButton')
            .text('Create Notebook')
            .prop('disabled', false);

        $('#notebookFormContainer').slideUp();
    }

    // Get server error message
    function getErrorMessage(xhr, defaultMessage) {

        if (xhr.responseJSON && xhr.responseJSON.message) {
            return xhr.responseJSON.message;
        }

        if (xhr.responseText) {
            return defaultMessage +
                ' Server response: ' + xhr.status +
                ' ' + xhr.statusText;
        }

        return defaultMessage;
    }

    // Display messages
    function showMessage(message, type) {

        let alertType = type === 'success'
            ? 'alert-success'
            : 'alert-danger';

        $('#message')
            .empty()
            .append(
                $('<div>')
                    .addClass('alert ' + alertType)
                    .text(message)
            );
    }

});
