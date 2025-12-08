$(document).ready(function () {
    $('.update-course-btn').on('click', function () {

        console.log("Update course btn clicked")
        const courseId = $(this).data('course-id')
        const name = $(this).data('course-name')
        const desc = $(this).data('description')
        const major = $(this).data('major')

        $('#course-name').val(name)
        $('#description').text(desc)
        $('#MajorId').val(major)

        $('#updateCourseModal').show()
        new bootstrap.Modal(document.getElementById('updateCourseModal')).show();
        console.log("Update course btn clicked")
    })
})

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

    FetchNewCourseData(jsonData)
})

function FetchNewCourseData(jsonData) {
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
            console.log('Fail: ', data)
            if (data.success) {
                console.log('Faild: ', data)
                window.location.href = '/Major/Major';
            } else {
                alert('Faild: ', data.message);
            }
        })
        .catch(error => {
            console.log('Error: ', error)
        })
}