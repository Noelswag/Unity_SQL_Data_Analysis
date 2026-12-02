<?php





$date = $_POST["date"];
$UID = $_POST["UID"];


echo $date;
echo $UID;


$servername = "localhost";
$username = "YOUR_DB_USER";
$password = "YOUR_DB_PASSWORD";
$dbname = "YOUR_DB_NAME";

$conn = new mysqli($servername, $username, $password, $dbname);

if ($conn->connect_error)
{
    die("connection failed: ". $conn->connect_error);
}
echo "connected successfuly";

$sql = "INSERT INTO `sessions` (user_id, session_start) VALUES ($UID,'$date')";
echo $sql;

if($conn->query($sql) === TRUE)
{
    echo "new record created successfully";
    echo "SID:" . $conn->insert_id;
}
else
{
    echo "Error: " . $sql . "<br>" . $conn->error;
}
?>