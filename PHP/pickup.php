<?php


echo "pickup.php called";


$x = $_POST["x"];
$y = $_POST["y"];
$z = $_POST["z"];
$date = $_POST["date"];
$SID = $_POST["SID"];
$type = $_POST["type"];


echo $x;
echo $y;
echo $z;
echo $date;
echo $SID;
echo $type;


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

$sql = "INSERT INTO `pickup_table` (session_id, x, y, z, time, item_type) VALUES ($SID, $x, $y, $z, '$date', '$type')";echo $sql;

if($conn->query($sql) === TRUE)
{
    echo "Item pickup recorded successfully";
}
else
{
    echo "Error: " . $sql . "<br>" . $conn->error;
}
?>