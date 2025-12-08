$(document).ready(function () {
    $('.update-major').on('click', function () {
        const id = $(this).data('major-id')
        const name = $(this).data('major-name')
        const desc = $(this).data('description')
        const isActive = $(this).data('is-active')


        // Insert to modal update
        if (isActive === 'true' || isActive === true) {
            $('#major-is-active').prop('checked', true);
        } else {
            $('#major-is-active').prop('checked', false);
        }
        $('#major-id').text(id)
        $('#major-name').val(name)
        $('#description').text(desc)

        showDetail()
    })
})
function showDetail() {
    const modal = new bootstrap.Modal(document.getElementById('updateMajorModal'));
    modal.show();
}

function GetData() {
    return {
        MajorId: $('#major-id').text(),
        MajorName: $('#major-name').val(),
        MajorDescription: $('#description').val(),
        IsActive: $('#major-is-active').is(':checked')
    }
}

$('#update-major-btn').on('click', function () {
    const data = GetData()

    const jsonData = JSON.stringify(data)

    FetchNewMajorata(jsonData)
})

function FetchNewMajorata(jsonData) {
    fetch('/Major/UpdateMajor', {   
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonData
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.json();
        })
        .then(data => {
            console.log('Success: ', data)
            if (data.success) {
                console.log('Success: ', data)
                window.location.href = '/Major/Major';
            } else {
                alert('Faild: ', data.message);
            }
        })
        .catch(error => {
            console.log('Error: ', error)
        })
}