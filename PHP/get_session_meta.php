<?php
header('Content-Type: application/json');
error_reporting(0); // Silent errors to keep JSON valid

$servername = "localhost";
$username = "YOUR_DB_USER";
$password = "YOUR_DB_PASSWORD";
$dbname = "YOUR_DB_NAME";

$conn = new mysqli($servername, $username, $password, $dbname);
if ($conn->connect_error) die(json_encode(["error" => "Connection failed"]));

$sid = isset($_GET['SID']) ? intval($_GET['SID']) : 1;

// 1. GET THE MAX SESSION ID (For your slider)
$maxSql = "SELECT MAX(session_id) as max_id FROM sessions";
$maxResult = $conn->query($maxSql);
$maxId = 100; // Default fallback
if ($maxResult && $row = $maxResult->fetch_assoc()) {
    $maxId = $row['max_id'];
}

// 2. GET THE OWNER NAME (For the label)
// We join 'sessions' and 'users' tables
$ownerSql = "SELECT u.first_name, u.last_name 
             FROM sessions s 
             JOIN users u ON s.user_id = u.user_id 
             WHERE s.session_id = $sid LIMIT 1";

$ownerResult = $conn->query($ownerSql);
$ownerName = "Unknown / No Session";

if ($ownerResult && $ownerResult->num_rows > 0) {
    $uRow = $ownerResult->fetch_assoc();
    $ownerName = $uRow['first_name'] . " " . $uRow['last_name'];
}

// 3. RETURN BOTH
echo json_encode([
    "session_id" => $sid,
    "owner" => $ownerName,
    "max_session_id" => (int)$maxId
]);

$conn->close();
?>