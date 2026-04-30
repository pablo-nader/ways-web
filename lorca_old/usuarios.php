<?php
$autofocus1='autofocus';
$subtitulo='';
$contenido='';
$mensaje='';
	if (@$_GET['opc']=='nuevo') {
		if(@$_GET['crear']=='Crear Usuario') {
			$nombre=$_GET['nombre'];
			$apellido=$_GET['apellido'];
			$user=$nombre.' '.$apellido;
			if(isset($_GET['dni'])) { 
				$dni=$_GET['dni']; 
				$dni=str_replace(".", "", $dni);
			} else $dni='';
			if(isset($_GET['nacimiento'])) {
				$nacimiento=$_GET['nacimiento'];
			} else $nacimiento='';
			$domicilio=$_GET['domicilio'];
			if(!empty($_GET['tel'])) {
				$tel=$_GET['tel'];
			} else $tel='';
			if(!empty($_GET['cel'])) {
				$cel=$_GET['cel'];
			} else $cel='';
			$mail=$_GET['mail'];
			$acuerdo=$_GET['acuerdo'];
							
			$crearUsuario="INSERT INTO usuarios (tipoUser, nombre, apellido, user, dni, nacimiento, domicilio, tel, cel, mail, acuerdo, lista) 
							VALUES ('1', '$nombre', '$apellido', '$user', '$dni', '$nacimiento', '$domicilio', '$tel', '$cel', '$mail', '$acuerdo', '1')";
			if(mysqli_query($conexion, $crearUsuario)) {
				$user=mysqli_insert_id($conexion);
				$contenido.='<div class="col-lg-12 alert alert-success rounded-0 me-3 ms-3">El Usuario se creó correctamente. En caso de necesitar privilegios adicionales, por favor editalos desde <a href="index.php?menu=usuarios&opc=editar&usuario='.$user.'">acá</a>.</div>';
			}
			else { 	$contenido.='<div class="col-lg-12 alert alert-danger rounded-0 me-3 ms-3">Ocurrió un error, la consulta ejecutada fue: '.$crearUsuario.'</div>'; }
		}
		else {
			$contenido.='
		<form class="row" method="get" name="usuarios" id="usuarios" action="" autocomplete="off">
			<input type="hidden" name="menu" value="usuarios">
			<input type="hidden" name="opc" value="nuevo">

			<div class="col-lg-12">
				<input style="text-align:center;" disabled type="text" id="nombre" name="nombre" value="Creando Usuario Nuevo > Datos del Cliente" class="form-control rounded-0 mb-3">
			</div>
			<label for="nombre" class="form-label col-lg-2 mb-3">Nombre</label>
			<div class="col-lg-4 mb-3">
				<input type="text" id="nombre" name="nombre" class="form-control rounded-0" autofocus required>
			</div>
			<label for="apellido" class="control-label col-lg-2 mb-3">Apellido</label>
			<div class="col-lg-4 mb-3">
				<input type="text" id="apellido" name="apellido" class="form-control rounded-0" required>
			</div>
			<label for="dni" class="form-label col-lg-2 mb-3">DNI</label>
			<div class="col-lg-4 mb-3">
				<input type="text" id="dni" name="dni" class="form-control rounded-0" required>
			</div>
			<label for="nacimiento" class="form-label col-lg-2 mb-3">Fecha Nacimiento</label>
			<div class="col-lg-4 mb-3">
				<input type="date" id="nacimiento" name="nacimiento" class="form-control rounded-0" required>
			</div>
			<label for="domicilio" class="form-label col-lg-2 mb-3">Domicilio</label>
			<div class="col-lg-4 mb-3">
				<input type="text" id="domicilio" name="domicilio" class="form-control rounded-0" required>
			</div>

			<label for="tel" class="form-label col-lg-2 mb-3">Telefono</label>
			<div class="col-lg-4 mb-3">
				<input type="text" id="tel" name="tel" class="form-control rounded-0">
			</div>
			
			<label for="cel" class="form-label col-lg-2 mb-3">Celular</label>
			<div class="col-lg-4 mb-3">
				<input type="text" id="cel" name="cel" class="form-control rounded-0">
			</div>

			<label for="mail" class="form-label col-lg-2 mb-3">E-mail</label>
			<div class="col-lg-4 mb-3">
				<input type="email" id="mail" name="mail"class="form-control rounded-0" required>
			</div>

			<label for="acuerdo" class="form-label col-lg-2 mb-3">Acuerdo</label>
			<div class="col-lg-4 mb-3">
				<input type="number" step="0.01" id="acuerdo" name="acuerdo"class="form-control rounded-0" required>
			</div>
				
			<div class="col-lg-6">
				<input type="submit" id="crear" name="crear" value="Crear Usuario" class="form-control btn btn-success rounded-0">
			</div>
		</form>';
		}
	}
	elseif (@$_GET['opc']=='editar') {
		$usuario=$_GET['usuario'];
		$datosUsuario=mysqli_query($conexion,"SELECT * FROM usuarios WHERE id='$usuario'");
		$mostrar=mysqli_fetch_assoc($datosUsuario);
		if(@$_GET['actualizar']=='Actualizar Datos') {
			$nombre=$_GET['nombre'];
			$apellido=$_GET['apellido'];
			if(isset($_GET['dni'])) { 
				$dni=$_GET['dni']; 
				$dni=str_replace(".", "", $dni);
			} else $dni='';	
			if(isset($_GET['nacimiento'])) {
				$nacimiento=$_GET['nacimiento'];
			} else $nacimiento='';
			$domicilio=$_GET['domicilio'];
			if(!empty($_GET['tel'])) {
				$tel=$_GET['tel'];
			} else $tel='';
			if(!empty($_GET['cel'])) {
				$cel=$_GET['cel'];
			} else $cel='';
			$mail=$_GET['mail'];
			$acuerdo=$_GET['acuerdo'];
			$saldo=$_GET['saldo'];
			
			$tipoUser=$_GET['tipoUser'];
			$user=$_GET['user'];
			$pass=$_GET['pass'];
			$lista=$_GET['lista'];

			$editarUsuario="UPDATE usuarios SET tipoUser='$tipoUser', nombre='$nombre', apellido='$apellido', user='$user', pass='$pass', lista='$lista', dni='$dni', nacimiento='$nacimiento', domicilio='$domicilio',	tel='$tel', cel='$cel', mail='$mail', acuerdo='$acuerdo', saldo='$saldo' WHERE id='$usuario'"; 
				if(mysqli_query($conexion,$editarUsuario)) {
					$contenido.='<div class="col-lg-12 alert alert-success rounded-0 me-3 ms-3">Los datos del Usuario se editaron correctamente</div>';
				}
				else { 	$contenido.='<div class="col-lg-12 alert alert-danger rounded-0 me-3 ms-3">Ocurrió un error, la consulta ejecutada fue: '.$editarUsuario.'</div>'; }

		}
		else {
			$contenido.='
		<form class="row" method="get" name="usuarios" id="usuarios" action="" autocomplete="off">
			<input type="hidden" name="menu" value="usuarios">
			<input type="hidden" name="opc" value="editar">
			<input type="hidden" name="usuario" value="'.$usuario.'">

			<div class="col-lg-6">
				<div class="row">
					<div class="col-lg-12">
						<input style="text-align:center;" disabled type="text" id="nombre" name="nombre" value="Datos del Usuario" class="form-control rounded-0 mb-3">
					</div>
					<label for="nombre" class="control-label col-lg-4 mb-3">Nombre</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="nombre" name="nombre" value="'.$mostrar['nombre'].'" class="form-control rounded-0" autofocus required>
					</div>
					<label for="apellido" class="control-label col-lg-4 mb-3">Apellido</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="apellido" name="apellido" value="'.$mostrar['apellido'].'" class="form-control rounded-0" required>
					</div>
					<label for="dni" class="control-label col-lg-4 mb-3">DNI</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="dni" name="dni" value="'.$mostrar['dni'].'" class="form-control rounded-0" required>
					</div>
					<label for="nacimiento" class="control-label col-lg-4 mb-3">F. Nacimiento</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="nacimiento" name="nacimiento" value="'.$mostrar['nacimiento'].'" class="form-control rounded-0" required>
					</div>
					<label for="domicilio" class="control-label col-lg-4 mb-3">Domicilio</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="domicilio" name="domicilio" value="'.$mostrar['domicilio'].'" class="form-control rounded-0" required>
					</div>
					<label for="tel" class="control-label col-lg-4 mb-3">Telefono</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="tel" name="tel" value="'.$mostrar['tel'].'" class="form-control rounded-0">
					</div>
					<label for="cel" class="control-label col-lg-4 mb-3">Celular</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="cel" name="cel" value="'.$mostrar['cel'].'" class="form-control rounded-0">
					</div>
					<label for="mail" class="control-label col-lg-4 mb-3">E-mail</label>
					<div class="col-lg-8 mb-3">
						<input type="email" id="mail" name="mail" value="'.$mostrar['mail'].'" class="form-control rounded-0" required>
					</div>
					<label for="acuerdo" class="control-label col-lg-4 mb-3">Acuerdo</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="acuerdo" name="acuerdo" value="'.$mostrar['acuerdo'].'" class="form-control rounded-0" required>
					</div>

					<label for="saldo" class="control-label col-lg-4 mb-3">Saldo</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="saldo" name="saldo" value="'.$mostrar['saldo'].'" class="form-control rounded-0	" required>
					</div>
				</div>
			</div>
			<div class="col-lg-6">
				<div class="row">
					<div class="col-lg-12">
						<input style="text-align:center;" disabled type="text" id="nombre" name="nombre" value="Datos de Sistema" class="form-control rounded-0 mb-3">
					</div>
					<label class="control-label col-lg-4 mb-3">Tipo de Usuario</label>
					<div class="col-lg-8 mb-3">';
			if($mostrar['tipoUser']==4) {
				$contenido.='<input disabled type="text" value="Super Administrador" class="form-control rounded-0">
							<input type="hidden" name="tipoUser" id="tipoUser" value="4" class="form-control">';
			}
			else {
				if($mostrar['tipoUser']==1) $selected1='selected';
				elseif($mostrar['tipoUser']==2) $selected2='selected';
				elseif($mostrar['tipoUser']==3) $selected3='selected';
				$contenido.='<select name="tipoUser" class="form-select rounded-0">
							<option value="1" '.@$selected1.'>Cliente</option>
							<option value="2" '.@$selected2.'>Vendedor</option>
							<option value="3" '.@$selected3.'>Administrador</option>
						</select>';
			}
					$contenido.='</div>
					<label for="user" class="control-label col-lg-4 mb-3">Usuario</label>
					<div class="col-lg-8 mb-3">
						<input type="text" id="user" name="user" value="'.$mostrar['user'].'" class="form-control rounded-0">
					</div>
					<label for="pass" class="control-label col-lg-4 mb-3">Contraseña</label>
					<div class="col-lg-8 mb-3">
						<input type="password" id="pass" name="pass" value="'.$mostrar['pass'].'" class="form-control rounded-0">
					</div>
					<label for="repass" class="control-label col-lg-4 mb-3">Repetir</label>
					<div class="col-lg-8 mb-3">
						<input type="password" id="repass" name="repass" value="'.$mostrar['pass'].'" class="form-control rounded-0">
					</div>
					<label for="pass" class="control-label col-lg-4 mb-3">Lista de Precios</label>
					<div class="col-lg-8 mb-3">';
				if($mostrar['lista']==1) $lista1='selected';
				elseif($mostrar['lista']==2) $lista2='selected';
				elseif($mostrar['lista']==3) $lista3='selected';
				elseif($mostrar['lista']==4) $lista4='selected';
				$contenido.='<select name="lista" class="form-select rounded-0">
							<option value="1" '.@$lista1.'>Normal</option>
							<option value="2" '.@$lista2.'>Descuento Especial</option>
							<option value="3" '.@$lista3.'>5% Descuento</option>
							<option value="4" '.@$lista4.'>10% Descuento</option>
						</select>';
			$contenido.='		
					</div>	
					<div class="col-lg-12 mb-3"><label class="control-label mb-3">&nbsp;</label></div>
					<div class="col-lg-12 mb-3"><input type="submit" class="form-control btn btn-success rounded-0" name="actualizar" value="Actualizar Datos"></div>
					<div class="col-lg-12 mb-3"><label class="control-label mb-3">&nbsp;</label></div>
					<div class="col-lg-12 mb-3"><input type="reset" class="form-control btn btn-dark rounded-0" value="Restablecer"></div>
				</div>				
			</div>
			
		</form>';
		}
	}
	elseif (@$_GET['opc']=='cc') { 
		@$id=$_GET['usuario'];
		if(isset($_GET['pago']) && isset($_GET['usuario'])) {
			if($_GET['pago']=='Cargar') {
				if(is_numeric($_GET['efectivo'])) { $efectivo=number_format($_GET['efectivo'],2,".",""); }
				else { $efectivo='0.00'; }
				if(is_numeric($_GET['tarjetas'])) { $tarjetas=number_format($_GET['tarjetas'],2,".",""); }
				else { $tarjetas='0.00'; }
				$fecha=date("Y-m-d H:i:s");
				$c_corriente=number_format((($tarjetas+$efectivo)*(-1)),2,".","");
				$vendedor=$_SESSION['login']['id'];
				$cliente=$_GET['usuario'];
				$cargarPago="INSERT INTO ventas (fecha,efectivo,tarjetas,c_corriente,vendedor,cliente,tipo,actualizada) VALUES ('$fecha','$efectivo','$tarjetas','$c_corriente','$vendedor','$cliente','3','1')";
				$cargarPago=mysqli_query($conexion,$cargarPago);
				$actualizarSaldo="UPDATE usuarios SET saldo=saldo+'$c_corriente' WHERE id='$cliente'";
				$actualizarSaldo=mysqli_query($conexion,$actualizarSaldo);
				echo '	<script language="javascript">
							window.location="index.php?menu=usuarios&opc=cc&usuario='.$cliente.'";
						</script>';
			}
		}
		elseif(isset($_GET['ajuste']) && isset($_GET['usuario'])) {
			if($_GET['ajuste']=='Cargar') {
				if(is_numeric($_GET['importe'])) { $importe=number_format($_GET['importe'],2,".",""); }
				else { $efectivo='0.00'; }
				$fecha=date("Y-m-d H:i:s");
				$c_corriente=number_format($importe,2,".","");
				$vendedor=$_SESSION['login']['id'];
				$cliente=$_GET['usuario'];
				if(empty($_GET['detalle'])) { $detalle='AJUSTE PERSONALIZADO'; }
				else { $detalle=strtoupper($_GET['detalle']); }
				$cargarPago="INSERT INTO ventas (fecha,c_corriente,vendedor,cliente,tipo,actualizada,obs) VALUES ('$fecha','$c_corriente','$vendedor','$cliente','5','1','$detalle')";
				$cargarPago=mysqli_query($conexion,$cargarPago);
				$actualizarSaldo="UPDATE usuarios SET saldo=saldo+'$c_corriente' WHERE id='$cliente'";
				$actualizarSaldo=mysqli_query($conexion,$actualizarSaldo);
				echo '	<script language="javascript">
							window.location="index.php?menu=usuarios&opc=cc&usuario='.$cliente.'";
						</script>';
			}
		}
		elseif(isset($_GET['actualizar']) && isset($_GET['usuario'])) {
			if($_GET['actualizar']=='Actualizar') {
				$importe=0;
				$articulos='';
				$obtenerVentas="SELECT * FROM ventas WHERE cliente='$id' AND actualizada='0'";
				$obtenerVentas=mysqli_query($conexion,$obtenerVentas);
				if(mysqli_num_rows($obtenerVentas)>0) {
					$listaCliente=mysqli_fetch_array(mysqli_query($conexion,"SELECT lista FROM usuarios WHERE id='$id'"));
					$listaCliente=$listaCliente[0];
					echo $listaCliente;
					while($mostrar=mysqli_fetch_assoc($obtenerVentas)) {
						$ticket=$mostrar['id'];
						$obtenerArticulos="SELECT articulos FROM ventas WHERE id='$ticket'";
						$obtenerArticulos=mysqli_fetch_assoc(mysqli_query($conexion,$obtenerArticulos));
						mysqli_query($conexion,"UPDATE ventas SET actualizada='1' WHERE id='$ticket'");
						$array = explode("*",$obtenerArticulos['articulos']);
						foreach($array as $id => $producto) {
							$art = explode("/",$producto);
							$of='OF';
							$pos = strpos($art[0],$of);
							if ($pos === false) {
								$barra=$art[0];
								if($listaCliente==2){ 
									$precio="SELECT precioEmp FROM articulos WHERE barra='$barra'";
									$precio=mysqli_fetch_array(mysqli_query($conexion,$precio));
									$precioNuevo=$precio[0]*$art[1];
									$precioViejo=$art[3]*$art[1];
									$diferencia=$precioNuevo-$precioViejo;
									$importe=$importe+$diferencia;
									$articulos.=$barra.'/'.$art[1].'/'.$art[2].'/'.$precio[0].'/'.$diferencia.'*';
								}
								else {
									$precio="SELECT precio FROM articulos WHERE barra='$barra'";
									$precio=mysqli_fetch_array(mysqli_query($conexion,$precio));
									$precioNuevo=$precio[0]*$art[1];
									$precioViejo=$art[3]*$art[1];
									$diferencia=$precioNuevo-$precioViejo;
									$importe=$importe+$diferencia;
									$articulos.=$barra.'/'.$art[1].'/'.$art[2].'/'.$precio[0].'/'.$diferencia.'*';
								}
							}
							else {
								$diferencia=($art[4])*(-1);
								$importe=$importe+$diferencia;
								$articulos.=$barra.'/-/'.$art[1].'/-/'.$diferencia.'*';
							}
						}
					}
					$articulos=trim($articulos,'*');
					$fecha=date("Y-m-d H:i:s");
					$c_corriente=$importe;
					$vendedor=$_SESSION['login']['id'];
					$cliente=$_GET['usuario'];
					$cargarActualizacion="INSERT INTO ventas (fecha,c_corriente,articulos,vendedor,cliente,tipo,actualizada) VALUES ('$fecha','$c_corriente','$articulos','$vendedor','$cliente','4','1')";
					$cargarActualizacion=mysqli_query($conexion,$cargarActualizacion);
					$actualizarSaldo=mysqli_query($conexion,"UPDATE usuarios SET saldo=saldo+'$c_corriente' WHERE id='$cliente'");
				}
				$cliente=$_GET['usuario'];
				echo '	<script language="javascript">
							window.location="index.php?menu=usuarios&opc=cc&usuario='.$cliente.'";
						</script>';
			}
		}
		if(isset($_GET['filtrar']) && isset($_GET['usuario'])) {
			if($_GET['filtrar']=='Filtrar') {
				$desde=$_GET['desde'];
				$hasta=$_GET['hasta'];
				$datos="SELECT * FROM ventas WHERE cliente='$id' AND fecha BETWEEN '$desde' AND '$hasta' ORDER BY fecha DESC";
			}
			elseif($_GET['filtrar']=='Ver Historico') {
				$datos="SELECT * FROM ventas WHERE cliente='$id' ORDER BY fecha DESC";
			}
			else {
				$datos="SELECT * FROM ventas WHERE cliente='$id' AND fecha BETWEEN date_sub(now(), interval 1 month)  AND NOW() ORDER BY fecha DESC";
			}
		}
		else {
			$datos="SELECT * FROM ventas WHERE cliente='$id' AND fecha BETWEEN date_sub(now(), interval 1 month)  AND NOW() ORDER BY fecha DESC";
		}
		$datos2="SELECT * FROM ventas WHERE cliente='$id' AND fecha BETWEEN date_sub(now(), interval 1 month)  AND NOW() ORDER BY fecha DESC";
		$datosCliente="SELECT * FROM usuarios WHERE id='$id'";
		$buscarDatosCliente=mysqli_query($conexion,$datosCliente);
		$mostrarDatosCliente=mysqli_fetch_assoc($buscarDatosCliente);
		$sumatoria=$mostrarDatosCliente['saldo'];
		$disponibilidad=number_format(($mostrarDatosCliente['acuerdo']-$mostrarDatosCliente['saldo']),2,".","");
		$ejecutar=mysqli_query($conexion,$datos);
		if(mysqli_num_rows($ejecutar)==0) { $ejecutar=mysqli_query($conexion,$datos2); }
		$subtitulo.='Cuenta Corriente';
		$contenido.='
		<div class="col-lg-12">
			<table class="table table-striped responsive-table table-hover table-bordered">
				<thead>
					<tr>
						<th>Cliente</th>
						<th>DNI</th>
						<th>Domicilio</th>
						<th>Celular</th>
						<th>Saldo</th>
						<th>Acuerdo</th>
						<th>Disponibilidad</th>
						<th colspan="3">Acciones</th>
					</tr>
				</thead>
				<tbody>
					<tr>
						<td>'.$mostrarDatosCliente['nombre'].' '.$mostrarDatosCliente['apellido'].'</td>
						<td>'.$mostrarDatosCliente['dni'].'</td>
						<td>'.$mostrarDatosCliente['domicilio'].'</td>
						<td>'.$mostrarDatosCliente['cel'].'</td>
						<td style="text-align:right;">'.$mostrarDatosCliente['saldo'].'<span style="float:left;">$</span></td>
						<td style="text-align:right;">'.$mostrarDatosCliente['acuerdo'].'<span style="float:left;">$</span></td>
						<td style="text-align:right;">'.$disponibilidad.'<span style="float:left;">$</span></td>
						<td style="border-right:none;"><a class="disabled"><i class="fa fa-print"></i></a></td>
						<td style="border-right:none;border-left:none;"><a title="Ingresar Pago" data-bs-toggle="modal" data-bs-target="#ingresarPago" href="#"><i class="fa fa-donate"></i></a></td>
						<td style="border-right:none;border-left:none;"><a class="disabled"><i class="fa fa-download"></i></a></td>
					</tr>
					<tr>
						<form method="get" name="filtrar" id="filtrar">
						<input type="hidden" name="menu" value="usuarios">
						<input type="hidden" name="opc" value="cc">
						<input type="hidden" name="usuario" value="'.@$_GET['usuario'].'">
						
						<td><strong>Filtrar</strong></td>
						<td style="text-align:right;" colspan="2"><input type="date" name="desde" id="desde" value="'.@$_GET['desde'].'"><span style="float:left;">Desde : </span></td>
						<td style="text-align:right;" colspan="2"><input type="date" name="hasta" id="hasta" value="'.@$_GET['hasta'].'"><span style="float:left;">Hasta : </span></td>
						<td style="text-align:center;"><input type="submit" name="filtrar" value="Filtrar" class="btn btn-primary rounded-0" style="padding:2px 10px;"></td>
						<td style="text-align:center;"><input type="submit" name="filtrar" value="Ver Historico" class="btn btn-success rounded-0" style="padding:2px 10px;"></td>
						<td style="border-right:none;"><a title="Ajuste Personalizado" data-bs-toggle="modal" data-bs-target="#ajustePersonalizado" href="#"><i class="far fa-edit"></i></a></td>
						<td style="border-right:none;border-left:none;"><a title="Actualizar Precios" data-bs-toggle="modal" data-bs-target="#actualizarPrecios" href="#"><i class="fa fa-undo-alt"></i></a></td>
						<td style="border-right:none;border-left:none;"><a href="index.php?menu=usuarios&opc=editar&usuario='.$_GET['usuario'].'"><i class="fa fa-user-edit"></i></a></td>
						</form>
					</tr>
				</tbody>
			</table>
		</div>
		<div class="col-lg-12">
			<table class="table table-striped responsive-table table-hover table-bordered">
				<thead>
					<tr>
						<th>Ticket</th>
						<th>Fecha</th>
						<th>Vendedor</th>
						<th colspan="2">Total</th>
						<th colspan="2">Efectivo</th>
						<th colspan="2">Tarjetas</th>
						<th colspan="2">Saldo</th>
						<th colspan="2">Final</th>
					</tr>
				</thead>
				<tbody>';
				while($mostrar=mysqli_fetch_assoc($ejecutar)) {
					$ticket='0001 - '.str_pad($mostrar['id'], 8, "0", STR_PAD_LEFT);
					$fechahora=explode(" ",$mostrar['fecha']);
					$fecha=explode("-",$fechahora[0]);
					$fecha=$fecha[2].'/'.$fecha[1].'/'.$fecha[0];
					$hora=explode(":",$fechahora[1]);
					$hora=$hora[0].':'.$hora[1];
					$vendedor=$mostrar['vendedor'];
					$vendedor=mysqli_query($conexion,"SELECT user FROM usuarios WHERE id='$vendedor'");
					$vendedor=mysqli_fetch_array($vendedor);
					if($mostrar['tipo']==1 || $mostrar['tipo']==2) {
						if($mostrar['eliminado']==1){
							$contenido.= '
							<tr style="background-color:orange;">
								<td><a href="" onclick="reTicket('.$mostrar['id'].')">'.$ticket.'</a></td>
								<td>'.$fecha.' '.$hora.'</td>
								<td>'.$vendedor[0].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['total'].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['efectivo'].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['tarjetas'].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['c_corriente'].'</td>
								<td style="border-right:none;font-weight:bold;">$</td>
								<td style="border-left:none;text-align:right;font-weight:bold;">'.$sumatoria.'</td>
							</tr>';
						}
						else {
							$contenido.= '
							<tr>
								<td><a href="" onclick="reTicket('.$mostrar['id'].')">'.$ticket.'</a></td>
								<td>'.$fecha.' '.$hora.'</td>
								<td>'.$vendedor[0].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['total'].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['efectivo'].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['tarjetas'].'</td>
								<td style="border-right:none;">$</td>
								<td style="border-left:none;text-align:right;">'.$mostrar['c_corriente'].'</td>
								<td style="border-right:none;font-weight:bold;">$</td>
								<td style="border-left:none;text-align:right;font-weight:bold;">'.$sumatoria.'</td>
							</tr>';	
						}
					}
					elseif($mostrar['tipo']==3) {
						$contenido.= '
						<tr>
							<td><a href="" onclick="reTicket('.$mostrar['id'].')">'.$ticket.'</a></td>
							<td>'.$fecha.' '.$hora.'</td>
							<td>'.$vendedor[0].'</td>
							<td colspan="6" style="text-align:center;">PAGO A CUENTA</td>
							<td style="border-right:none;">$</td>
							<td style="border-left:none;text-align:right;">'.$mostrar['c_corriente'].'</td>
							<td style="border-right:none;font-weight:bold;">$</td>
							<td style="border-left:none;text-align:right;font-weight:bold;">'.$sumatoria.'</td>
						</tr>';
					}
					elseif($mostrar['tipo']==4) {
						$contenido.= '
						<tr>
							<td><a href="" onclick="reTicket('.$mostrar['id'].')">'.$ticket.'</a></td>
							<td>'.$fecha.' '.$hora.'</td>
							<td>'.$vendedor[0].'</td>
							<td colspan="6" style="text-align:center;">ACTUALIZACION DE PRECIOS</td>
							<td style="border-right:none;">$</td>
							<td style="border-left:none;text-align:right;">'.$mostrar['c_corriente'].'</td>
							<td style="border-right:none;font-weight:bold;">$</td>
							<td style="border-left:none;text-align:right;font-weight:bold;">'.$sumatoria.'</td>
						</tr>';
					}
					elseif($mostrar['tipo']==5) {
						$contenido.= '
						<tr>
							<td><a href="" onclick="reTicket('.$mostrar['id'].')">'.$ticket.'</a></td>
							<td>'.$fecha.' '.$hora.'</td>
							<td>'.$vendedor[0].'</td>
							<td colspan="6" style="text-align:center;">'.$mostrar['obs'].'</td>
							<td style="border-right:none;">$</td>
							<td style="border-left:none;text-align:right;">'.$mostrar['c_corriente'].'</td>
							<td style="border-right:none;font-weight:bold;">$</td>
							<td style="border-left:none;text-align:right;font-weight:bold;">'.$sumatoria.'</td>
						</tr>';
					}
					$sumatoria=number_format(($sumatoria-$mostrar['c_corriente']),2,".","");
				}
				$contenido.='</tbody>
			</table>
		</div>';
	}
	else {
		$consulta = mysqli_query($conexion,"SELECT * FROM usuarios WHERE id<>'1'");
		$contenido.= '
		<div class="col-lg-12">
			<table id="dataTable" class="table table-bordered table-condensed table-hover table-striped">
				<thead>
					<tr>
						<tr>
						<th>Cliente</th>
						<th>Nombre</th>
						<th>Direccion</th>
						<th>Telefono</th>
						<th>Saldo</th>
						<th>Acuerdo</th>
						<th style="text-align:center;"><i class="fa fa-user"></i></th>
						<th style="text-align:center;"><i class="fa fa-search"></i></th>
					</tr>
					</tr>
				</thead>
				<tbody>';
		while($usuarios = mysqli_fetch_assoc($consulta)) {
			if($usuarios['cel']==0) { 
				if($usuarios['tel']==0) { 
					$telefono='';		
					$iconTel='';					
				}
				else {
					$telefono=$usuarios['tel'];
					$iconTel='<i class="fa fa-home"></i>';
				}
			}
			else {
				$telefono=$usuarios['cel'];
				$iconTel='<i class="fa fa-phone"></i>';
			}
			if($usuarios['tipoUser']==2 || $usuarios['tipoUser']==3 || $usuarios['tipoUser']==4) { 
				$privilegios='<i class="fa fa-user-cog"></i>';
			}
			else {
				$privilegios='';
			}
			$contenido.= '
					<tr>
						<td>'.str_pad($usuarios['id'],4,"0", STR_PAD_LEFT).'</td>
						<td title="'.$usuarios['user'].'"><span style="float:right;">'.$privilegios.'</span>'.$usuarios['nombre'].' '.$usuarios['apellido'].'</td>
						<td>'.$usuarios['domicilio'].'</td>
						<td style="text-align:right;">'.$telefono.'<span style="float:left;">'.$iconTel.'</span></td>
						<td style="text-align:right;">'.number_format($usuarios['saldo'],2,".",",").'<span style="float:left;">$</span></td>
						<td style="text-align:right;">'.number_format($usuarios['acuerdo'],2,".",",").'<span style="float:left;">$</span></td>
						<td style="text-align:center;"><a href="index.php?menu=usuarios&opc=editar&usuario='.$usuarios['id'].'"><i class="fa fa-user-edit"></i></a></td>
						<td style="text-align:center;"><a href="index.php?menu=usuarios&opc=cc&usuario='.$usuarios['id'].'"><i class="fa fa-search"></i></a></td>
					</tr>';
		}
		$contenido.= '	</tbody>
			</table>
		</div>';
	} 		
?>
<div class="box">
	<header>
		<div class="icons iconsW">
			<a title="Ver Usuarios" style="color:#333;" class="btn-lg" href="index.php?menu=usuarios">
				<i class="fa fa-search"></i>
				<span class="menuW">Ver Usuarios</span>
		</div>
		<div class="icons iconsW">
			<a title="Ver Cuentas Corriente" style="color:#333;" data-bs-toggle="modal" class="btn-lg" href="#" data-bs-target="#buscarCliente">
				<i class="fab fa-creative-commons"></i>
				<span class="menuW">Cuenta Corriente</span>
			</a>
		</div>		
		<div class="icons iconsW" style="width:86px;">
			<a title="Crear Usuario" style="color:#333;" class="btn-lg" href="index.php?menu=usuarios&opc=nuevo">
				<i class="fa fa-user-plus"></i>
				<span class="menuW">Crear Usuario</span>
			</a>
		</div>		
	</header>
	<div class="body" style="min-height:400px;">
		<div class="row">
			<?php echo $contenido; ?>
		</div>
	</div>
</div>

<div id="buscarCliente" class="modal fade" data-bs-backdrop="static" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
	<div class="modal-dialog modal-xl">
		<div class="modal-content rounded-0">
			<div class="modal-header">
				<h5 class="modal-title" id="exampleModalLabel">Ingrese el nombre o número de Cliente:</h5>
				<button type="button" class="btn-close rounded-0" data-bs-dismiss="modal" aria-label="Close"></button>
			</div>
			<div class="modal-body">
				<form class="row" name="codigo" id="codigo" method="get" action="" autocomplete="off">
					<div class="col-lg-12">	
						<input type="hidden" id="menu" name="menu" value="usuarios">
						<input type="hidden" id="opc" name="opc" value="cc">
						<input type="text" id="buscarClientes" name="buscarClientes" class="form-control mb-3 rounded-0" onKeyUp="mostrarClientesCC();">
					</div>
				</form>
			</div>
			<div class="modal-footer">
				<div class="col-lg-12" id="mostrarClientes"></div>
			</div>
		</div>
	</div>	
</div>

<div id="ingresarPago" class="modal fade" data-bs-backdrop="static" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
	<div class="modal-dialog modal-xl">
		<div class="modal-content rounded-0">
			<div class="modal-header">
				<h5 class="modal-title">Cargar Pago > Ingresar el monto:</h5>
				<button type="button" class="btn-close rounded-0" data-bs-dismiss="modal" aria-label="Close"></button>
			</div>
			<div class="modal-body">
				<form class="row" name="pago" id="pago" method="get" action="" autocomplete="off">	
					<div class="col-lg-2"></div>
					<div class="col-lg-4">
						<input type="hidden" id="menu" name="menu" value="usuarios" class="form-control">
						<input type="hidden" id="opc" name="opc" value="cc" class="form-control">
						<input type="hidden" id="usuario" name="usuario" value="<?php echo @$id; ?>" class="form-control">
						<input type="number" step="0.25" id="efectivo" name="efectivo" value="" class="form-control rounded-0">
					</div>
					<div class="col-lg-4">
						<input type="number" step="0.01" id="tarjetas" name="tarjetas" value="" class="form-control rounded-0">
					</div>
					<div class="col-lg-1">
						<input type="submit" id="pago" name="pago" value="Cargar" class="btn btn-success rounded-0">
					</div>
					<div class="col-lg-1"></div>

					<div class="col-lg-2"></div>
					<div class="col-lg-4" style="text-align:center;">
						<strong>Efectivo</strong>
					</div>
					<div class="col-lg-4" style="text-align:center;">
						<strong>Tarjetas</strong>
					</div>
					<div class="col-lg-1"></div>
					<div class="col-lg-1"></div>
				</form>
			</div>
		</div>
	</div>
</div>

<div id="ajustePersonalizado" class="modal fade" data-bs-backdrop="static" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
	<div class="modal-dialog modal-xl">
		<div class="modal-content rounded-0">
			<div class="modal-header">
				<h5 class="modal-title">Ajuste > Ingresar detalle:</h5>
				<button type="button" class="btn-close rounded-0" data-bs-dismiss="modal" aria-label="Close"></button>
			</div>
			<div class="modal-body">
				<form class="row" name="pago" id="pago" method="get" action="" autocomplete="off">	
					<div class="col-lg-2"></div>
					<div class="col-lg-4">
						<input type="hidden" id="menu" name="menu" value="usuarios" class="form-control">
						<input type="hidden" id="opc" name="opc" value="cc" class="form-control">
						<input type="hidden" id="usuario" name="usuario" value="<?php echo @$id; ?>" class="form-control">
						<input type="text" id="detalle" name="detalle" value="" class="form-control rounded-0">
					</div>
					<div class="col-lg-4">
						<input type="number" step="0.01" id="importe" name="importe" value="" class="form-control rounded-0">
					</div>
					<div class="col-lg-1">
						<input type="submit" id="ajuste" name="ajuste" value="Cargar" class="btn btn-success rounded-0">
					</div>
					<div class="col-lg-1"></div>

					<div class="col-lg-2"></div>
					<div class="col-lg-4" style="text-align:center;">
						<strong>Detalle</strong>
					</div>
					<div class="col-lg-4" style="text-align:center;">
						<strong>Importe</strong>
					</div>
					<div class="col-lg-1"></div>
					<div class="col-lg-1"></div>
				</form>
			</div>
		</div>
	</div>
</div>

<div id="actualizarPrecios" class="modal fade" data-bs-backdrop="static" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
	<div class="modal-dialog modal-lg">
		<div class="modal-content rounded-0">
			<div class="modal-header">
				<h5 class="modal-title">¡¡ Se actualizaran los precios de la cuenta corriente al dia de la fecha !!</h5>
				<button type="button" class="btn-close rounded-0" data-bs-dismiss="modal" aria-label="Close"></button>
			</div>
			<div class="modal-body">
				<form class="row" name="precios" id="precios" method="get" action="" autocomplete="off">	
					<div class="col-lg-2"></div>
					<div class="col-lg-4">
					<input type="hidden" id="menu" name="menu" value="usuarios" class="form-control">
							<input type="hidden" id="opc" name="opc" value="cc" class="form-control">
							<input type="hidden" id="usuario" name="usuario" value="<?php echo @$id; ?>" class="form-control">
							<input type="submit" id="actualizar" name="actualizar" value="Actualizar" class="form-control btn btn-lg btn-success rounded-0">
							
					</div>
					<div class="col-lg-4">
						<input type="submit" id="actualizar" name="actualizar" value="Cancelar" class="form-control btn btn-lg btn-dark rounded-0">
					</div>
					<div class="col-lg-2"></div>
				</form>
			</div>
		</div>
	</div>
</div>




