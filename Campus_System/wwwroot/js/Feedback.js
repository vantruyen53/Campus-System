$(document).ready(function () {
    $('.view-detail-fb-btn').on('click', function () {
        const index = $(this).data('index');
        const studentName = $(this).data('student-name');
        const category = $(this).data('category');
        const rating = $(this).data('rating');
        const createAt = $(this).data('create-at');    
        const content = $(this).data('content');


        if (rating == "VeryGood") {
            $('#modal-rating').addClass('bg-success')
        } else if (rating == "Good") {
            $('#modal-rating').addClass('bg-primary')
        } else if (rating == "Normal") {
            $('#modal-rating').addClass('bg-warning')
        } else if (rating == "Bad") {
            $('#modal-rating').addClass('bg-danger')
        }

        $('#modal-index').text(index)
        $('#modal-studentName').text(studentName)
        $('#modal-category').text(category)
        $('#modal-rating').text(rating)
        $('#modal-createAt').text(createAt)
        $('#modal-content').text(content)

        showDetail()
    })
})
function showDetail() {
    const modal = new bootstrap.Modal(document.getElementById('feedbackDetailModal'));
    modal.show();
}