<?php


echo "death.php called";


$x = $_POST["x"];
$y = $_POST["y"];
$z = $_POST["z"];
$date = $_POST["date"];
$SID = $_POST["SID"];
$attempt = $_POST["attempt"];


echo $x;
echo $y;
echo $z;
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

$sql = "INSERT INTO `death_table` (session_id, position_x, position_y, position_z, time, attempt_number) VALUES ($SID, $x, $y, $z, '$date', $attempt)";
echo $sql;

if($conn->query($sql) === TRUE)
{
    echo "new record created successfully";
}
else
{
    echo "Error: " . $sql . "<br>" . $conn->error;
}
?>