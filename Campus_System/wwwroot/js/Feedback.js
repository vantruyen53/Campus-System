$(document).ready(function () {
    $('.view-detail-fb-btn').on('click', function () {
        const index = $(this).data('index');
        const studentName = $(this).data('student-name');
        const category = $(this).data('category');
        const rating = $(this).data('rating');
        const createAt = $(this).data('create-at');
        const content = $(this).data('content');

        // Xóa class cũ và thêm class mới
        const ratingBadge = $('#modal-rating');
        ratingBadge.removeClass('bg-success bg-primary bg-warning bg-danger');

        switch (rating) {
            case "Very Good":
                ratingBadge.addClass('bg-success');
                break;
            case "Good":
                ratingBadge.addClass('bg-primary');
                break;
            case "Normal":
                ratingBadge.addClass('bg-warning');
                break;
            case "Bad":
                ratingBadge.addClass('bg-danger');
                break;
        }

        // Set data vào modal
        $('#modal-index').text(index);
        $('#modal-studentName').text(studentName);
        $('#modal-category').text(category);
        $('#modal-rating').text(rating);
        $('#modal-createAt').text(createAt);
        $('#modal-content').text(content);

        // Hiển thị modal
        $('#feedbackDetailModal').modal('show');
    })
})