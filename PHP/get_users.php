<?php
// 1. Headers First
header('Content-Type: application/json');

// 2. Silent Connection (No echos!)
$servername = "localhost";
$username = "YOUR_DB_USER";
$password = "YOUR_DB_PASSWORD";
$dbname = "YOUR_DB_NAME";

// Suppress warnings/errors so they don't break JSON
error_reporting(0); 
ini_set('display_errors', 0);

$conn = new mysqli($servername, $username, $password, $dbname);

if ($conn->connect_error) { 
    // Return a JSON error object, NOT plain text
    die(json_encode(["error" => "Connection failed"])); 
}

// 3. Fetch Data
$sql = "SELECT user_id, first_name, last_name FROM users";
$result = $conn->query($sql);

$rows = array();
if ($result && $result->num_rows > 0) {
    while($row = $result->fetch_assoc()) {
        $rows[] = $row;
    }
}

// 4. The ONLY Output
echo json_encode($rows);

$conn->close();
?>