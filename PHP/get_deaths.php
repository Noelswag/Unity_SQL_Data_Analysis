<?php
header('Content-Type: application/json');
error_reporting(0);
$conn = new mysqli("localhost", "YOUR_DB_USER", "YOUR_DB_PASSWORD", "YOUR_DB_NAME");

$mode = $_GET['mode'];
$id = intval($_GET['id']);

if ($mode == "SID") {
    // FIX: rename columns AND set hardcoded 'Death' string
    $sql = "SELECT position_x AS x, position_y AS y, position_z AS z, 'Death' AS sub_type 
            FROM death_table WHERE session_id = $id";
} else {
    // Base query: Joins sessions to get user data
    $sql = "SELECT d.position_x AS x, d.position_y AS y, d.position_z AS z, 'Death' AS sub_type 
            FROM death_table d 
            JOIN sessions s ON d.session_id = s.session_id";
    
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
?>