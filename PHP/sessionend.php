<?php

$date = $_POST["date"];
$SID = $_POST["SID"];

echo $date;
echo $SID;

$servername = "localhost";
$username = "YOUR_DB_USER";
$password = "YOUR_DB_PASSWORD";
$dbname = "YOUR_DB_NAME";

$conn = new mysqli($servername, $username, $password, $dbname);

if ($conn->connect_error) {
    die("connection failed: ". $conn->connect_error);
}
echo "connected successfuly";

$sql = "UPDATE `sessions` SET session_end = '$date' WHERE session_id = $SID";
echo $sql;

if($conn->query($sql) === TRUE) {
    echo "record modified successfully";
    $result = $conn->query("SELECT user_id FROM sessions WHERE Session_id = $SID");
    if (!$result) {
        echo "SELECT error: " . $conn->error;
    } else if ($row = $result->fetch_assoc()) {
        echo "UID:" . $row['user_id'];
    } else {
        echo "No row found for Session_ID $SID";
    }
} else {
    echo "Error: " . $sql . "<br>" . $conn->error;
}

$conn->close();
?>