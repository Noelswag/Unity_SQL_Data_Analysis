<?php
header('Content-Type: application/json');
error_reporting(0);

$conn = new mysqli("localhost", "YOUR_DB_USER", "YOUR_DB_PASSWORD", "YOUR_DB_NAME");
if ($conn->connect_error) { die(json_encode(["items" => []])); }

$mode = $_GET['mode'];
$id = intval($_GET['id']);

if ($mode == "SID") {
    $sql = "SELECT x, y, z, type AS sub_type FROM enemy_deaths WHERE session_id = $id";
} else {
    // Base query
    $sql = "SELECT e.x, e.y, e.z, e.type AS sub_type 
            FROM enemy_deaths e 
            JOIN sessions s ON e.session_id = s.session_id";
    
    // Only filter by user ID if ID is NOT 0
    if ($id != 0) {
        $sql .= " WHERE s.user_id = $id";
    }
}

$result = $conn->query($sql);
$rows = [];
if ($result) {
    while($row = $result->fetch_assoc()) {
        $row['x'] = (float)$row['x'];
        $row['y'] = (float)$row['y'];
        $row['z'] = (float)$row['z'];
        $rows[] = $row;
    }
}

echo json_encode(["items" => $rows]);
$conn->close();
?>