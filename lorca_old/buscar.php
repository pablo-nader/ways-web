<?php
	require_once './conexion.php';
	
	$conexion = mysqli_connect(HOST, USER, PASSWORD, DATABASE);

	$consultaBusqueda = $_POST['valorBusqueda'] == '**' ? '999999999' : $_POST['valorBusqueda'];
	
	$condicional = strlen($consultaBusqueda) < 7 ? "WHERE Id LIKE '$consultaBusqueda'" : "WHERE barra LIKE '$consultaBusqueda'";

	//Filtro anti-XSS
	$caracteres_malos = array("<", ">", "\"", "'", "/", "<", ">", "'", "/");
	$caracteres_buenos = array("& lt;", "& gt;", "& quot;", "& #x27;", "& #x2F;", "& #060;", "& #062;", "& #039;", "& #047;");
	$consultaBusqueda = str_replace($caracteres_malos, $caracteres_buenos, $consultaBusqueda);

	if (isset($consultaBusqueda)) {
		$consulta = mysqli_query($conexion, "SELECT * FROM articulos $condicional AND activo='1'");

		if (mysqli_num_rows($consulta) == 1) {
			$resultados = mysqli_fetch_assoc($consulta);
			echo $resultados['nombre'], ',', $resultados['precio'];
		}
	}
	else echo '';