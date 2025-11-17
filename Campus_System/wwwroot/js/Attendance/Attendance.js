const saveRollCall = document.getElementById("saveAttendance")
const groupCourseId = saveRollCall.dataset.groupcourseId;
saveRollCall.onclick = (e) => {
    e.preventDefault()
    const attendanceData = [];

    const listRow = document.getElementsByTagName("tr")
    let hasError = false;
    Array.from(listRow).forEach((student) => {
        if (student.dataset.studentId) {
            const s = GetData(student);
            if (s === null) {
                hasError = true;
                document.getElementById("message-js").innerHTML = 
                    `<div class="alert alert-danger alert-dismissible fade show small text-center" role="alert">
                        <strong>Please fix the errors below and try again:</strong>
                        <ul class="mb-0 mt-2">
                            <li>Vui lòng điểm danh đầy đủ các sinh viên trong danh sách</li>
                        </ul>
                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                    </div>`
                return
            }
            attendanceData.push(s);
        }
    })
    if (hasError) {
        return
    } else {
        const jsonAttendanceData = JSON.stringify(attendanceData)
        FetchAttendanceData(jsonAttendanceData, groupCourseId)
    }
}

function GetData(student) {
    //Get student Id
    const studentId = student.dataset.studentId

    //Get student Status
    const radioChecked = student.querySelector(`input[name = "${studentId}"]:checked`)
    if (!radioChecked || radioChecked == undefined || radioChecked == null) {
        return null;
    }
    const status = radioChecked.value;
    let statusValue;
    if (status === "Present") {
        statusValue = 1; 
    } else if (status === "Absent") {
        statusValue = 0; 
    } else {
        statusValue = 0; 
    }
    //Get note for student
    const note = student.querySelector(".note-for-student").value

    console.log('StudentId: ', studentId ,' - Status: '+statusValue ,' - Note: ', note)


    return {
        StudentId: studentId,
        StudentStatus: statusValue,
        Note: note
    }
}

function FetchAttendanceData(jsonAttendanceData, groupCourseId) {
    fetch(`/RollCall/ActionRollCall?GroupCourseId=${groupCourseId}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: jsonAttendanceData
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
                window.location.href = '/RollCall/Index';
            } else {
                alert('Faild: ', data.message); 
            }
        })
        .catch(error => {
            console.log('Error: ', error)
        })
}