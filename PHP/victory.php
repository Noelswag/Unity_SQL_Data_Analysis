<?php


echo "victory.php called";


$date = $_POST["date"];
$SID = $_POST["SID"];
$attempt = $_POST["attempt"];


echo $date;
echo $SID;
echo $attempt;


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

$sql = "INSERT INTO `victory_table` (session_id, time, attempt_number) VALUES ($SID, '$date', $attempt)";echo $sql;

if($conn->query($sql) === TRUE)
{
    echo "Victory recorded successfully";
}
else
{
    echo "Error: " . $sql . "<br>" . $conn->error;
}
?>