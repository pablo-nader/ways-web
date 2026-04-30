<?php
$contenido='';
$mensaje='';
	if (@$_GET['opc']=='nuevo') {
		if(isset($_POST['id'])){
			// Crear Articulo
			if(@$_POST['crear']=='crear'){
				//Datos del articulo
				$barra=$_POST['barra'];
				$codigo=$_POST['codigo'];
				$nombre=ucwords($_POST['nombre']);
				$nombreOferta=ucwords($_POST['nombreOferta']);
				if(empty($_POST['lista'])) { $_POST['lista']='0.00'; }
				$lista=number_format($_POST['lista'],2,".","");
				if(empty($_POST['dtoGral'])) { $_POST['dtoGral']='0.00'; }
				$dtoGral=number_format($_POST['dtoGral'],2,".","");
				if(empty($_POST['costo'])) { $_POST['costo']='0.00'; }
				$costo=number_format($_POST['costo'],2,".","");
				if(empty($_POST['costoOferta'])) { $_POST['costoOferta']='0.00'; }
				$costoOferta=number_format($_POST['costoOferta'],2,".","");
				if(empty($_POST['precio'])) { $_POST['precio']='0.00'; }
				$precio=number_format($_POST['precio'],2,".","");
				if(empty($_POST['precioOferta'])) { $_POST['precioOferta']='0.00'; }
				$precioOferta=number_format($_POST['precioOferta'],2,".","");
				if(empty($_POST['precioCant'])) { $_POST['precioCant']='0.00'; }
				$precioCant=number_format($_POST['precioCant'],2,".","");
				if(empty($_POST['precioEmp'])) { $_POST['precioEmp']='0.00'; }
				$precioEmp=number_format($_POST['precioEmp'],2,".","");
				if(empty($_POST['existencia'])) { $_POST['existencia']='0'; }
				$existencia=number_format($_POST['existencia'],2,".","");
				if(empty($_POST['existenciaMinima'])) { $_POST['existenciaMinima']='0'; }
				$existenciaMinima=$_POST['existenciaMinima'];
				if(empty($_POST['reposicion'])) { $_POST['reposicion']='0'; }
				$reposicion=$_POST['reposicion'];
				if(empty($_POST['uBulto'])) { $_POST['uBulto']='0'; }
				$uBulto=$_POST['uBulto'];
				$activo=$_POST['activo'];
				$producto=$_POST['producto'];
				$tolerancia='0.00';
				$caja=$_POST['caja'];
				$proveedor=$_POST['proveedor'];
				$marca=$_POST['marca'];
				$grupo=$_POST['grupo'];
				//Opciones de Oferta
				$ofertaDia=$_POST['ofertaDia'];
				
				if(empty($_POST['ofertaDiaDesdeHasta'])) { $ofertaDiaDesde='0000-00-00'; $ofertaDiaHasta='0000-00-00'; }
				else {
					$obtenerOfertaDia=explode(" - ",$_POST['ofertaDiaDesdeHasta']);
					$convertDiaDesde=explode("/",$obtenerOfertaDia[0]);
					$ofertaDiaDesde=$convertDiaDesde[2].'-'.$convertDiaDesde[1].'-'.$convertDiaDesde[0];
					$convertDiaHasta=explode("/",$obtenerOfertaDia[1]);
					$ofertaDiaHasta=$convertDiaHasta[2].'-'.$convertDiaHasta[1].'-'.$convertDiaHasta[0];
				}
				$ofertaHora=$_POST['ofertaHora'];
				if(empty($_POST['ofertaHoraDesdeHasta'])) { $ofertaHoraDesde='00:00:00'; $ofertaHoraHasta='00:00:00'; }
				else {
					$obtenerOfertaHora=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[0]=substr($obtenerOfertaHora[0],0,5);
					$convertHoraDesde=explode(":",$obtenerOfertaHora[0]);
					$ofertaHoraDesde=$convertHoraDesde[0].':'.$convertHoraDesde[1].':00';
					$obtenerOfertaHasta=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[1]=substr($obtenerOfertaHora[1],0,5);
					$convertHoraHasta=explode(":",$obtenerOfertaHora[1]);
					$ofertaHoraHasta=$convertHoraHasta[0].':'.$convertHoraHasta[1].':00';
				}
				$ofertaCant=$_POST['ofertaCant'];
				$ofertaCantN=$_POST['ofertaCantN'];
				$consultaArticulo="INSERT INTO articulos (barra,codigo,nombre,nombreOferta,lista,dtoGral,costo,costoOferta,precio,precioOferta,precioCant,precioEmp,tolerancia,caja,proveedor,marca,grupo,ofertaDia,ofertaDiaDesde,ofertaDiaHasta,ofertaHora,ofertaHoraDesde,ofertaHoraHasta,ofertaCant,ofertaCantN,existencia,existenciaMinima,reposicion,uBulto,activo,producto) VALUES ('$barra','$codigo','$nombre','$nombreOferta','$lista','$dtoGral','$costo','$costoOferta','$precio','$precioOferta','$precioCant','$precioEmp','$tolerancia','$caja','$proveedor','$marca','$grupo','$ofertaDia','$ofertaDiaDesde','$ofertaDiaHasta','$ofertaHora','$ofertaHoraDesde','$ofertaHoraHasta','$ofertaCant','$ofertaCantN','$existencia','$existenciaMinima','$reposicion','$uBulto','$activo','$producto')";
				if($crearArticulo=mysqli_query($conexion,$consultaArticulo)) {
					$id=mysqli_insert_id($conexion);
					$mensaje='
					<div class="alert alert-success">
						El Articulo '.$nombre.' (ID: '.str_pad($id,4,"0",STR_PAD_LEFT).') ha sido creado correctamente.<br>
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al crear el Articulo.<br>
						'.$consultaArticulo.'
					</div>';
				}
			}
			//Editar Articulo
			elseif(@$_POST['accion']=='Editar Articulo') {
				//Datos del articulo
				$id=$_POST['id'];
				$barra=$_POST['barra'];
				$codigo=$_POST['codigo'];
				$nombre=ucwords($_POST['nombre']);
				$nombreOferta=ucwords($_POST['nombreOferta']);
				if(empty($_POST['lista'])) { $_POST['lista']='0.00'; }
				$lista=number_format($_POST['lista'],2,".","");
				if(empty($_POST['dtoGral'])) { $_POST['dtoGral']='0.00'; }
				$dtoGral=number_format($_POST['dtoGral'],2,".","");
				if(empty($_POST['costo'])) { $_POST['costo']='0.00'; }
				$costo=number_format($_POST['costo'],2,".","");
				if(empty($_POST['costoOferta'])) { $_POST['costoOferta']='0.00'; }
				$costoOferta=number_format($_POST['costoOferta'],2,".","");
				if(empty($_POST['precio'])) { $_POST['precio']='0.00'; }
				$precio=number_format($_POST['precio'],2,".","");
				if(empty($_POST['precioOferta'])) { $_POST['precioOferta']='0.00'; }
				$precioOferta=number_format($_POST['precioOferta'],2,".","");
				if(empty($_POST['precioCant'])) { $_POST['precioCant']='0.00'; }
				$precioCant=number_format($_POST['precioCant'],2,".","");
				if(empty($_POST['precioEmp'])) { $_POST['precioEmp']='0.00'; }
				$precioEmp=number_format($_POST['precioEmp'],2,".","");
				if(empty($_POST['existencia'])) { $_POST['existencia']='0'; }
				$existencia=number_format($_POST['existencia'],2,".","");
				if(empty($_POST['existenciaMinima'])) { $_POST['existenciaMinima']='0'; }
				$existenciaMinima=$_POST['existenciaMinima'];
				if(empty($_POST['reposicion'])) { $_POST['reposicion']='0'; }
				$reposicion=$_POST['reposicion'];
				if(empty($_POST['uBulto'])) { $_POST['uBulto']='0'; }
				$uBulto=$_POST['uBulto'];
				$activo=$_POST['activo'];
				$producto=$_POST['producto'];
				$tolerancia='0.00';
				$caja=$_POST['caja'];
				$proveedor=$_POST['proveedor'];
				$marca=$_POST['marca'];
				$grupo=$_POST['grupo'];
				//Opciones de Oferta
				$ofertaDia=$_POST['ofertaDia'];
				
				if(empty($_POST['ofertaDiaDesdeHasta'])) { $ofertaDiaDesde='0000-00-00'; $ofertaDiaHasta='0000-00-00'; }
				else {
					$obtenerOfertaDia=explode(" - ",$_POST['ofertaDiaDesdeHasta']);
					$convertDiaDesde=explode("/",$obtenerOfertaDia[0]);
					$ofertaDiaDesde=$convertDiaDesde[2].'-'.$convertDiaDesde[1].'-'.$convertDiaDesde[0];
					$convertDiaHasta=explode("/",$obtenerOfertaDia[1]);
					$ofertaDiaHasta=$convertDiaHasta[2].'-'.$convertDiaHasta[1].'-'.$convertDiaHasta[0];
				}
				$ofertaHora=$_POST['ofertaHora'];
				if(empty($_POST['ofertaHoraDesdeHasta'])) { $ofertaHoraDesde='00:00:00'; $ofertaHoraHasta='00:00:00'; }
				else {
					$obtenerOfertaHora=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[0]=substr($obtenerOfertaHora[0],0,5);
					$convertHoraDesde=explode(":",$obtenerOfertaHora[0]);
					$ofertaHoraDesde=$convertHoraDesde[0].':'.$convertHoraDesde[1].':00';
					$obtenerOfertaHasta=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[1]=substr($obtenerOfertaHora[1],0,5);
					$convertHoraHasta=explode(":",$obtenerOfertaHora[1]);
					$ofertaHoraHasta=$convertHoraHasta[0].':'.$convertHoraHasta[1].':00';
				}
				$ofertaCant=$_POST['ofertaCant'];
				$ofertaCantN=$_POST['ofertaCantN'];
				
				// PRIMERO OBTENEMOS LOS DATOS INICIALES DEL ARTICULO
				$datosIniciales=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT * FROM articulos WHERE ID='$id'"));
				$fecha=date("Y-m-d H:i:s");
				$usuario=$_SESSION['login']['id'];
								
				$barraAnt=$datosIniciales['barra'];
				$codigoAnt=$datosIniciales['codigo'];
				$nombreAnt=$datosIniciales['nombre'];
				$nombreOfertaAnt=$datosIniciales['nombreOferta'];
				$listaAnt=$datosIniciales['lista'];
				$dtoGralAnt=$datosIniciales['dtoGral'];
				$costoAnt=$datosIniciales['costo'];
				$costoOfertaAnt=$datosIniciales['costoOferta'];
				$precioAnt=$datosIniciales['precio'];
				$precioOfertaAnt=$datosIniciales['precioOferta'];
				$precioCantAnt=$datosIniciales['precioCant'];
				$precioEmpAnt=$datosIniciales['precioEmp'];
				$existenciaAnt=$datosIniciales['existencia'];
				$existenciaMinimaAnt=$datosIniciales['existenciaMinima'];
				$reposicionAnt=$datosIniciales['reposicion'];
				$uBultoAnt=$datosIniciales['uBulto'];
				$activoAnt=$datosIniciales['activo'];
				$productoAnt=$datosIniciales['producto'];
				$toleranciaAnt='0.00';
				$cajaAnt=$datosIniciales['caja'];
				$proveedorAnt=$datosIniciales['proveedor'];
				$marcaAnt=$datosIniciales['marca'];
				$grupoAnt=$datosIniciales['grupo'];
				$ofertaDiaAnt=$datosIniciales['OfertaDia'];
				$ofertaDiaDesdeAnt=$datosIniciales['OfertaDiaDesde'];
				$ofertaDiaHastaAnt=$datosIniciales['OfertaDiaHasta'];
				$ofertaHoraAnt=$datosIniciales['OfertaHora'];
				$ofertaHoraDesdeAnt=$datosIniciales['OfertaHoraDesde'];
				$ofertaHoraHastaAnt=$datosIniciales['OfertaHoraHasta'];
				$ofertaCantAnt=$datosIniciales['OfertaCant'];
				$ofertaCantNAnt=$datosIniciales['OfertaCantN'];
							
				$consultaArticulo="UPDATE articulos SET codigo='$codigo',nombre='$nombre', nombreOferta='$nombreOferta', lista='$lista', dtoGral='$dtoGral', costo='$costo', costoOferta='$costoOferta', precio='$precio', precioOferta='$precioOferta', precioCant='$precioCant', precioEmp='$precioEmp', tolerancia='$tolerancia', caja='$caja', proveedor='$proveedor', marca='$marca', grupo='$grupo', ofertaDia='$ofertaDia', ofertaDiaDesde='$ofertaDiaDesde', ofertaDiaHasta='$ofertaDiaHasta', ofertaHora='$ofertaHora', ofertaHoraDesde='$ofertaHoraDesde', ofertaHoraHasta='$ofertaHoraHasta',	ofertaCant='$ofertaCant', ofertaCantN='$ofertaCantN', existencia='$existencia', existenciaMinima='$existenciaMinima', reposicion='$reposicion', uBulto='$uBulto', activo='$activo', producto='$producto' WHERE id='$id'";
				if($editarArticulo=mysqli_query($conexion,$consultaArticulo)) {
				/* if($editarArticulo=mysqli_query($conexion,"UPDATE articulos SET nombre='$nombre', proveedor='$proveedor', grupo='$grupo' WHERE id='$id'")) { */
					$mensaje='
					<div class="alert alert-success">
						El Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido editado correctamente.<br>
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al editar el Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.').<br>
						'.$consultaArticulo.'
					</div>';
				}
			}
		}
		if(isset($_GET['id'])){
			$id=$_GET['id'];
			$buscarArticulo=mysqli_query($conexion,"SELECT * FROM articulos WHERE barra='$id'");
			if(mysqli_num_rows($buscarArticulo)==1) {
				$mostrarArticulo=mysqli_fetch_assoc($buscarArticulo);
				$boton='
					<label class="control-label col-lg-4"></label>
					<div class="col-lg-4">
						<input name="deshacer" id="deshacer" type="reset" class="form-control btn btn-default" value="Deshacer">
					</div>
					<div class="col-lg-4">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Editar Articulo">
					</div>';
				$editar=TRUE;
				$mensaje='
					<div class="alert alert-warning">
						Estás a punto de editar el Articulo '.$mostrarArticulo['nombre'].' ('.str_pad($mostrarArticulo['ID'],4,"0",STR_PAD_LEFT).').
					</div>';
			}
			else { 
				$editar=FALSE;
				if(isset($_GET['desde'])) {
					$desde=$_GET['desde'];
					$buscarArticulo=mysqli_query($conexion,"SELECT * FROM articulos WHERE ID='$desde'");
					if(mysqli_num_rows($buscarArticulo)==1) {
						$mostrarArticulo=mysqli_fetch_assoc($buscarArticulo);
						$mostrarArticulo['barra']=$id;
						$mostrarArticulo['nombre']='';
						$mostrarArticulo['codigo']='';
						$mostrarArticulo['existencia']='';
						$mostrarArticulo['ID']='';
					}
				}
				else {
					$mostrarArticulo['barra']=$id;
				}
			}
		}
		else {
			$disabled='disabled';
			$boton='
					<label class="control-label col-lg-8"></label>
					<div class="col-lg-4">
						<input name="crear" id="crear" type="hidden" class="form-control" value="crear">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Crear Articulo" disabled>
					</div>';
			
		}
		if (@$editar==FALSE) { 
			$boton='
					<label class="control-label col-lg-8"></label>
					<div class="col-lg-4">
						<input name="crear" id="crear" type="hidden" class="form-control" value="crear">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Crear Articulo" '.@$disabled.'>
					</div>';
		}
	$contenido.='<div class="col-lg-12">'.$mensaje.'</div>
	<form class="form-horizontal" name="articulos" id="articulos" method="post" action="index.php?menu=articulos&opc=nuevo" autocomplete="off">
		<div class="col-lg-6">	
			<div class="form-group">
				<label for="id" class="control-label col-lg-4">ID</label>
				<div class="col-lg-8">
					<input type="text" id="id" name="id" value="'.@$mostrarArticulo['ID'].'" readonly class="form-control" '.@$disabled.'>
				</div>
			</div>
			<div class="form-group">
				<label for="barra" class="control-label col-lg-4">Codigo</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input type="text" id="barra" name="barra" value="'.@$mostrarArticulo['barra'].'" readonly class="form-control" '.@$disabled.'>
						<span class="input-group-addon"><a data-toggle="modal" data-placement="bottom" href="#buscarArticulo" onclick="modalFocus(\'buscarArticulo\')"><i class="fa fa-search"></i></a></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="codigo" class="control-label col-lg-4">Codigo Interno</label>
				<div class="col-lg-8">
					<input type="text" id="codigo" name="codigo" value="'.@$mostrarArticulo['codigo'].'" class="form-control" '.@$disabled.'>
				</div>
			</div>
			<div class="form-group">
				<label for="nombre" class="control-label col-lg-4">Nombre</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombre'].'" id="nombre" name="nombre" autofocus  '.@$disabled.'>
				</div>
			</div>
			<div class="form-group">
				<label for="nombreOferta" class="control-label col-lg-4">Nombre Oferta</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombreOferta'].'" id="nombreOferta" name="nombreOferta" '.@$disabled.'>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="lista" class="control-label col-lg-4">Precio Costo (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="lista" name="lista" class="form-control" type="text" value="'.@$mostrarArticulo['lista'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="dtoGral" class="control-label col-lg-4">Descuento</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="dtoGral" name="dtoGral" class="form-control" type="text" value="'.@$mostrarArticulo['dtoGral'].'" '.@$disabled.'>
						<span class="input-group-addon"><span style="font-weight:bold;">%</span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costo" class="control-label col-lg-4">Precio Costo (Nominal)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="costo" name="costo" class="form-control" type="text" value="'.@$mostrarArticulo['costo'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costoOferta" class="control-label col-lg-4">Precio Costo (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="costoOferta" name="costoOferta" class="form-control" type="text" value="'.@$mostrarArticulo['costoOferta'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="precio" class="control-label col-lg-4">Precio Venta (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precio" name="precio" class="form-control" type="text" value="'.@$mostrarArticulo['precio'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioOferta" class="control-label col-lg-4">Precio Venta (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioOferta" name="precioOferta" class="form-control" type="text" value="'.@$mostrarArticulo['precioOferta'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioCant" class="control-label col-lg-4">Precio Venta (Cant)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioCant" name="precioCant" class="form-control" type="text" value="'.@$mostrarArticulo['precioCant'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioEmp" class="control-label col-lg-4">Precio Venta (Empl)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioEmp" name="precioEmp" class="form-control" type="text" value="'.@$mostrarArticulo['precioEmp'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="existencia" class="control-label col-lg-4">Existencias</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="existencia" name="existencia" class="form-control" type="text" value="'.@$mostrarArticulo['existencia'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="existenciaMinima" class="control-label col-lg-4">Existencia Minima</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="existenciaMinima" name="existenciaMinima" class="form-control" type="text" value="'.@$mostrarArticulo['existenciaMinima'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="reposicion" class="control-label col-lg-4">Reposicion</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="reposicion" name="reposicion" class="form-control" type="text" value="'.@$mostrarArticulo['reposicion'].'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
		</div>
		<div class="col-lg-6">
				
			<div class="form-group">
				<label class="control-label col-lg-4">Caja</label>
				<div class="col-lg-8">
					<select name="caja" id="caja" class="form-control chzn-select" '.@$disabled.'>';
						$obtenerCaja=mysqli_query($conexion,"SELECT id,nombre FROM caja ORDER BY nombre");
						while($mostrarCaja=mysqli_fetch_assoc($obtenerCaja)) {
							if(@$mostrarArticulo['caja']==$mostrarCaja['id']) {
								$contenido.='
						<option selected value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Proveedor</label>
				<div class="col-lg-8">
					<select name="proveedor" id="proveedor" class="form-control chzn-select" '.@$disabled.'>';
						$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
						while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
							if(@$mostrarArticulo['proveedor']==$mostrarProveedor['id']) {
								$contenido.='
						<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Marca</label>
				<div class="col-lg-8">
					<select name="marca" id="marca" class="form-control chzn-select" '.@$disabled.'>';
						$obtenerMarca=mysqli_query($conexion,"SELECT id,nombre FROM marcas ORDER BY nombre");
						while($mostrarMarca=mysqli_fetch_assoc($obtenerMarca)) {
							if(@$mostrarArticulo['marca']==$mostrarMarca['id']) {
								$contenido.='
						<option selected value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Grupo</label>
				<div class="col-lg-8">
					<select name="grupo" id="grupo" class="form-control chzn-select" '.@$disabled.'>';
						$obtenerGrupo=mysqli_query($conexion,"SELECT id,nombre FROM grupos ORDER BY nombre");
						while($mostrarGrupo=mysqli_fetch_assoc($obtenerGrupo)) {
							if(@$mostrarArticulo['grupo']==$mostrarGrupo['id']) {
								$contenido.='
						<option selected value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}	
						}
						if(@$mostrarArticulo['OfertaDia']==1) { 
							$diaChecked1='checked'; 
							$diaDesde=explode("-",$mostrarArticulo['OfertaDiaDesde']); // aaaa-mm-dd
							$diaDesde=$diaDesde[2].'/'.$diaDesde[1].'/'.$diaDesde[0]; // dd/mm/aaaa
							$diaHasta=explode("-",$mostrarArticulo['OfertaDiaHasta']); // aaaa-mm-dd
							$diaHasta=$diaHasta[2].'/'.$diaHasta[1].'/'.$diaHasta[0]; // dd/mm/aaaa
							$dia=$diaDesde.' - '.$diaHasta;
						}
						elseif(@$mostrarArticulo['OfertaDia']==0) { $diaChecked2='checked'; }
						else { $diaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaHora']==1) { 
							$horaChecked1='checked'; 
							$horaDesde=explode(":",$mostrarArticulo['OfertaHoraDesde']); // hh:mm:ss
							$horaDesde=$horaDesde[0].':'.$horaDesde[1].' hs'; //  hh:mm:ss
							$horaHasta=explode(":",$mostrarArticulo['OfertaHoraHasta']); // hh:mm:ss
							$horaHasta=$horaHasta[0].':'.$horaHasta[1].' hs'; // hh:mm:ss
							$hora=$horaDesde.' - '.$horaHasta;
						}
						elseif(@$mostrarArticulo['OfertaHora']==0) { $horaChecked2='checked'; }
						else { $horaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaCant']==1) { $cantChecked1='checked'; }
						elseif(@$mostrarArticulo['OfertaCant']==0) { $cantChecked2='checked'; }
						else { $cantChecked2='checked'; }
						if(@$mostrarArticulo['producto']==1) { $productoChecked1='checked'; }
						elseif(@$mostrarArticulo['producto']==0) { $productoChecked2='checked'; }
						else { $productoChecked1='checked'; }
						if(@$mostrarArticulo['activo']==1) { $activoChecked1='checked'; }
						elseif(@$mostrarArticulo['activo']==0) { $activoChecked2='checked'; }
						else { $activoChecked1='checked'; }
			   $contenido.='
					</select>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Dias</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
							
								<input type="radio" name="ofertaDia" value="1" '.@$disabled.' '.@$diaChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaDia" value="0" '.@$disabled.' '.@$diaChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Fecha Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input name="ofertaDiaDesdeHasta" id="ofertaDiaDesdeHasta" class="form-control" type="text" data-mask="99/99/9999 - 99/99/9999" value="'.@$dia.'" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-calendar"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Horas</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="ofertaHora" value="1" '.@$disabled.' '.@$horaChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaHora" value="0" '.@$disabled.' '.@$horaChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Horario Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input name="ofertaHoraDesdeHasta" id="ofertaHoraDesdeHasta" class="form-control" type="text" value="'.@$hora.'" data-mask="99:99 hs - 99:99 hs" '.@$disabled.'>
						<span class="input-group-addon"><span class="glyphicon glyphicon-time"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Cantidad</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="ofertaCant" value="1" '.@$disabled.' '.@$cantChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaCant" value="0" '.@$disabled.' '.@$cantChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Cantidad</label>
				<div class="col-lg-8">
					<input name="ofertaCantN" id="ofertaCantN" class="form-control" value="'.@$mostrarArticulo['OfertaCantN'].'" type="text" '.@$disabled.'>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Unidades por Bulto</label>
				<div class="col-lg-8">
					<input name="uBulto" id="uBulto" class="form-control" value="'.@$mostrarArticulo['uBulto'].'" type="text" '.@$disabled.'>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Producto/Servicio</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-6">
								<input type="radio" name="producto" value="1" '.@$disabled.' '.@$productoChecked1.'> Producto
							</div>
							<div class="col-lg-6">
								<input type="radio" name="producto" value="0" '.@$disabled.' '.@$productoChecked2.'> Servicio
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Activo</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="activo" value="1" '.@$disabled.' '.@$activoChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="activo" value="0" '.@$disabled.' '.@$activoChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<br>
			<br>
			<div class="form-group">
				'.$boton.'
			</div>
		</div>
	</form>
		
	<div class="col-lg-12">
		<div class="col-lg-1"></div>
		<div class="col-lg-10"><hr></div>
		<div class="col-lg-1"></div>
		<table class="table table-striped responsive-table table-hover table-bordered">
			<thead>
				<tr>
					<th>ID</th>
					<th>Nombre</th>
					<th>Lista</th>
					<th>Venta</th>
					<th>Proveedor</th>
					<th>Grupo</th>
					<th>Caja</th>
				</tr>
			</thead>
			<tbody>';
	$buscarArticulos=mysqli_query($conexion,"SELECT * FROM articulos ORDER BY id DESC LIMIT 30");
	while($mostrarArticulos=mysqli_fetch_assoc($buscarArticulos)) {
		$prov=$mostrarArticulos['proveedor'];
		$b_prov=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM proveedores WHERE id='$prov'"));
		$grup=$mostrarArticulos['grupo'];
		$b_grup=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM grupos WHERE id='$grup'"));
		$caja=$mostrarArticulos['caja'];
		$b_caja=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM caja WHERE id='$caja'"));
		$contenido.= '
				<tr>
					<td><a href="index.php?menu=articulos&opc=nuevo&id='.@$mostrarArticulos['barra'].'">'.str_pad(@$mostrarArticulos['ID'],4,"0",STR_PAD_LEFT).'</a></td>
					<td>'.$mostrarArticulos['nombre'].'</td>
					<td>'.$mostrarArticulos['lista'].'</td>
					<td>'.$mostrarArticulos['precio'].'</td>
					<td>'.$b_prov[0].'</td>
					<td>'.$b_grup[0].'</td>
					<td>'.$b_caja[0].'</td>
				</tr>
			';
	}
	$contenido.='
			</tbody>
		</table>
	</div>
	';	
	}
	elseif (@$_GET['opc']=='editarPrecio') {
		if(isset($_POST['id'])){
			//Editar Articulo
			if(@$_POST['accion']=='Editar Articulo') {
				//Datos del articulo
				$id=$_POST['id'];
				if(empty($_POST['lista'])) { $_POST['lista']='0.00'; }
				$lista=number_format($_POST['lista'],2,".","");
				if(empty($_POST['dtoGral'])) { $_POST['dtoGral']='0.00'; }
				$dtoGral=number_format($_POST['dtoGral'],2,".","");
				if(empty($_POST['costo'])) { $_POST['costo']='0.00'; }
				$costo=number_format($_POST['costo'],2,".","");
				if(empty($_POST['costoOferta'])) { $_POST['costoOferta']='0.00'; }
				$costoOferta=number_format($_POST['costoOferta'],2,".","");
				if(empty($_POST['precio'])) { $_POST['precio']='0.00'; }
				$precio=number_format($_POST['precio'],2,".","");
				if(empty($_POST['precioOferta'])) { $_POST['precioOferta']='0.00'; }
				$precioOferta=number_format($_POST['precioOferta'],2,".","");
				if(empty($_POST['precioCant'])) { $_POST['precioCant']='0.00'; }
				$precioCant=number_format($_POST['precioCant'],2,".","");
				if(empty($_POST['precioEmp'])) { $_POST['precioEmp']='0.00'; }
				$precioEmp=number_format($_POST['precioEmp'],2,".","");
				$nombre=$_POST['nombre'];
				//Opciones de Oferta
				$ofertaDia=$_POST['ofertaDia'];
				
				if(empty($_POST['ofertaDiaDesdeHasta'])) { $ofertaDiaDesde='0000-00-00'; $ofertaDiaHasta='0000-00-00'; }
				else {
					$obtenerOfertaDia=explode(" - ",$_POST['ofertaDiaDesdeHasta']);
					$convertDiaDesde=explode("/",$obtenerOfertaDia[0]);
					$ofertaDiaDesde=$convertDiaDesde[2].'-'.$convertDiaDesde[1].'-'.$convertDiaDesde[0];
					$convertDiaHasta=explode("/",$obtenerOfertaDia[1]);
					$ofertaDiaHasta=$convertDiaHasta[2].'-'.$convertDiaHasta[1].'-'.$convertDiaHasta[0];
				}
				$ofertaHora=$_POST['ofertaHora'];
				if(empty($_POST['ofertaHoraDesdeHasta'])) { $ofertaHoraDesde='00:00:00'; $ofertaHoraHasta='00:00:00'; }
				else {
					$obtenerOfertaHora=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[0]=substr($obtenerOfertaHora[0],0,5);
					$convertHoraDesde=explode(":",$obtenerOfertaHora[0]);
					$ofertaHoraDesde=$convertHoraDesde[0].':'.$convertHoraDesde[1].':00';
					$obtenerOfertaHasta=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[1]=substr($obtenerOfertaHora[1],0,5);
					$convertHoraHasta=explode(":",$obtenerOfertaHora[1]);
					$ofertaHoraHasta=$convertHoraHasta[0].':'.$convertHoraHasta[1].':00';
				}
				$ofertaCant=$_POST['ofertaCant'];
				$existencia=$_POST['existencia'];
				$ofertaCantN=$_POST['ofertaCantN'];
				
								// PRIMERO OBTENEMOS LOS DATOS INICIALES DEL ARTICULO
				$datosIniciales=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT * FROM articulos WHERE ID='$id'"));
				$fecha=date("Y-m-d H:i:s");
				$usuario=$_SESSION['login']['id'];
								
				$barraAnt=$datosIniciales['barra'];
				$codigoAnt=$datosIniciales['codigo'];
				$nombreAnt=$datosIniciales['nombre'];
				$nombreOfertaAnt=$datosIniciales['nombreOferta'];
				$listaAnt=$datosIniciales['lista'];
				$dtoGralAnt=$datosIniciales['dtoGral'];
				$costoAnt=$datosIniciales['costo'];
				$costoOfertaAnt=$datosIniciales['costoOferta'];
				$precioAnt=$datosIniciales['precio'];
				$precioOfertaAnt=$datosIniciales['precioOferta'];
				$precioCantAnt=$datosIniciales['precioCant'];
				$precioEmpAnt=$datosIniciales['precioEmp'];
				$existenciaAnt=$datosIniciales['existencia'];
				$existenciaMinimaAnt=$datosIniciales['existenciaMinima'];
				$reposicionAnt=$datosIniciales['reposicion'];
				$uBultoAnt=$datosIniciales['uBulto'];
				$activoAnt=$datosIniciales['activo'];
				$productoAnt=$datosIniciales['producto'];
				$toleranciaAnt='0.00';
				$cajaAnt=$datosIniciales['caja'];
				$proveedorAnt=$datosIniciales['proveedor'];
				$marcaAnt=$datosIniciales['marca'];
				$grupoAnt=$datosIniciales['grupo'];
				$ofertaDiaAnt=$datosIniciales['OfertaDia'];
				$ofertaDiaDesdeAnt=$datosIniciales['OfertaDiaDesde'];
				$ofertaDiaHastaAnt=$datosIniciales['OfertaDiaHasta'];
				$ofertaHoraAnt=$datosIniciales['OfertaHora'];
				$ofertaHoraDesdeAnt=$datosIniciales['OfertaHoraDesde'];
				$ofertaHoraHastaAnt=$datosIniciales['OfertaHoraHasta'];
				$ofertaCantAnt=$datosIniciales['OfertaCant'];
				$ofertaCantNAnt=$datosIniciales['OfertaCantN'];
								
				$consultaArticulo="UPDATE articulos SET lista='$lista', dtoGral='$dtoGral', costo='$costo', costoOferta='$costoOferta', precio='$precio', precioOferta='$precioOferta', precioCant='$precioCant', precioEmp='$precioEmp', ofertaDia='$ofertaDia', ofertaDiaDesde='$ofertaDiaDesde', ofertaDiaHasta='$ofertaDiaHasta', ofertaHora='$ofertaHora', ofertaHoraDesde='$ofertaHoraDesde', ofertaHoraHasta='$ofertaHoraHasta',	ofertaCant='$ofertaCant', ofertaCantN='$ofertaCantN', existencia='$existencia' WHERE id='$id'";
				if($editarArticulo=mysqli_query($conexion,$consultaArticulo)) {
				/* if($editarArticulo=mysqli_query($conexion,"UPDATE articulos SET nombre='$nombre', proveedor='$proveedor', grupo='$grupo' WHERE id='$id'")) { */
					$mensaje='
					<div class="alert alert-success">
						El Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido editado correctamente. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al editar el Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.'). <a href="javascript:window.history.go(-2)">Volver.</a><br>
						'.$consultaArticulo.'
					</div>';
				}
			}
		}
		elseif(isset($_GET['id'])){
			$id=$_GET['id'];
			$buscarArticulo=mysqli_query($conexion,"SELECT * FROM articulos WHERE ID='$id'");
			if(mysqli_num_rows($buscarArticulo)==1) {
				$mostrarArticulo=mysqli_fetch_assoc($buscarArticulo);
				$editar=TRUE;
				$mensaje='
					<div class="alert alert-warning">
						Estás a punto de editar el articulo '.$mostrarArticulo['nombre'].' ('.str_pad($mostrarArticulo['ID'],4,"0",STR_PAD_LEFT).'). <br>
						Desde este panel se pueden modificar los precios y ofertas, pero no el resto del articulo.
					</div>';
			}
			else { 
				$mensaje='
					<div class="alert alert-danger">
						El numero de Articulo no se encuentra en la Base de Datos. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				$editar=FALSE;
			}
		}
		else {
				$mensaje='
					<div class="alert alert-danger">
						No se ha definido un ID para editar. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				$editar=FALSE;
		}
		if (@$editar==TRUE) { 
	$contenido.='<div class="col-lg-12">'.$mensaje.'</div>
	<form class="form-horizontal" name="articulos" id="articulos" method="post" action="index.php?menu=articulos&opc=editarPrecio" autocomplete="off">
		<div class="col-lg-6">	
			<div class="form-group">
				<label for="id" class="control-label col-lg-4">ID</label>
				<div class="col-lg-8">
					<input type="text" name="id" value="'.@$mostrarArticulo['ID'].'" class="form-control" disabled>
					<input type="hidden" id="id" name="id" value="'.@$mostrarArticulo['ID'].'" class="form-control">
				</div>
			</div>
			<div class="form-group">
				<label for="barra" class="control-label col-lg-4">Codigo</label>
				<div class="col-lg-8">
					<input type="text" id="barra" name="barra" value="'.@$mostrarArticulo['barra'].'" class="form-control" disabled>
				</div>
			</div>
			<div class="form-group">
				<label for="codigo" class="control-label col-lg-4">Codigo Interno</label>
				<div class="col-lg-8">
					<input type="text" id="codigo" name="codigo" value="'.@$mostrarArticulo['codigo'].'" class="form-control" disabled>
				</div>
			</div>
			<div class="form-group">
				<label for="nombre" class="control-label col-lg-4">Nombre</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombre'].'" id="nombre" name="nombre" disabled>
					<input class="form-control" type="hidden" value="'.@$mostrarArticulo['nombre'].'" id="nombre" name="nombre">
				</div>
			</div>
			<div class="form-group">
				<label for="nombreOferta" class="control-label col-lg-4">Nombre Oferta</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombreOferta'].'" id="nombreOferta" name="nombreOferta" disabled>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="lista" class="control-label col-lg-4">Precio Costo (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="lista" name="lista" class="form-control" type="text" value="'.@$mostrarArticulo['lista'].'" tabindex="1" autofocus>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="dtoGral" class="control-label col-lg-4">Descuento</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="dtoGral" name="dtoGral" class="form-control" type="text" value="'.@$mostrarArticulo['dtoGral'].'" tabindex="2">
						<span class="input-group-addon"><span style="font-weight:bold;">%</span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costo" class="control-label col-lg-4">Precio Costo (Nominal)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="costo" name="costo" class="form-control" type="text" value="'.@$mostrarArticulo['costo'].'" tabindex="3">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costoOferta" class="control-label col-lg-4">Precio Costo (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="costoOferta" name="costoOferta" class="form-control" type="text" value="'.@$mostrarArticulo['costoOferta'].'" tabindex="4">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="precio" class="control-label col-lg-4">Precio Venta (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precio" name="precio" class="form-control" type="text" value="'.@$mostrarArticulo['precio'].'" tabindex="5">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioOferta" class="control-label col-lg-4">Precio Venta (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioOferta" name="precioOferta" class="form-control" type="text" value="'.@$mostrarArticulo['precioOferta'].'" tabindex="6">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioCant" class="control-label col-lg-4">Precio Venta (Cant)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioCant" name="precioCant" class="form-control" type="text" value="'.@$mostrarArticulo['precioCant'].'" tabindex="7">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioEmp" class="control-label col-lg-4">Precio Venta (Empl)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioEmp" name="precioEmp" class="form-control" type="text" value="'.@$mostrarArticulo['precioEmp'].'" tabindex="8">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="existencia" class="control-label col-lg-4">Existencias</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="existencia" name="existencia" class="form-control" type="text" value="'.@$mostrarArticulo['existencia'].'">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="existenciaMinima" class="control-label col-lg-4">Existencia Minima</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="existenciaMinima" name="existenciaMinima" class="form-control" type="text" value="'.@$mostrarArticulo['existenciaMinima'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="reposicion" class="control-label col-lg-4">Reposicion</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="reposicion" name="reposicion" class="form-control" type="text" value="'.@$mostrarArticulo['reposicion'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
		</div>
		<div class="col-lg-6">
				
			<div class="form-group">
				<label class="control-label col-lg-4">Caja</label>
				<div class="col-lg-8">
					<select name="caja" id="caja" class="form-control chzn-select" disabled>';
						$obtenerCaja=mysqli_query($conexion,"SELECT id,nombre FROM caja ORDER BY nombre");
						while($mostrarCaja=mysqli_fetch_assoc($obtenerCaja)) {
							if(@$mostrarArticulo['caja']==$mostrarCaja['id']) {
								$contenido.='
						<option selected value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Proveedor</label>
				<div class="col-lg-8">
					<select name="proveedor" id="proveedor" class="form-control chzn-select" disabled>';
						$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
						while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
							if(@$mostrarArticulo['proveedor']==$mostrarProveedor['id']) {
								$contenido.='
						<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Marca</label>
				<div class="col-lg-8">
					<select name="marca" id="marca" class="form-control chzn-select" disabled>';
						$obtenerMarca=mysqli_query($conexion,"SELECT id,nombre FROM marcas ORDER BY nombre");
						while($mostrarMarca=mysqli_fetch_assoc($obtenerMarca)) {
							if(@$mostrarArticulo['marca']==$mostrarMarca['id']) {
								$contenido.='
						<option selected value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Grupo</label>
				<div class="col-lg-8">
					<select name="grupo" id="grupo" class="form-control chzn-select" disabled>';
						$obtenerGrupo=mysqli_query($conexion,"SELECT id,nombre FROM grupos ORDER BY nombre");
						while($mostrarGrupo=mysqli_fetch_assoc($obtenerGrupo)) {
							if(@$mostrarArticulo['grupo']==$mostrarGrupo['id']) {
								$contenido.='
						<option selected value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}	
						}
						if(@$mostrarArticulo['OfertaDia']==1) { 
							$diaChecked1='checked'; 
							$diaDesde=explode("-",$mostrarArticulo['OfertaDiaDesde']); // aaaa-mm-dd
							$diaDesde=$diaDesde[2].'/'.$diaDesde[1].'/'.$diaDesde[0]; // dd/mm/aaaa
							$diaHasta=explode("-",$mostrarArticulo['OfertaDiaHasta']); // aaaa-mm-dd
							$diaHasta=$diaHasta[2].'/'.$diaHasta[1].'/'.$diaHasta[0]; // dd/mm/aaaa
							$dia=$diaDesde.' - '.$diaHasta;
						}
						elseif(@$mostrarArticulo['OfertaDia']==0) { $diaChecked2='checked'; }
						else { $diaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaHora']==1) { 
							$horaChecked1='checked'; 
							$horaDesde=explode(":",$mostrarArticulo['OfertaHoraDesde']); // hh:mm:ss
							$horaDesde=$horaDesde[0].':'.$horaDesde[1].' hs'; //  hh:mm:ss
							$horaHasta=explode(":",$mostrarArticulo['OfertaHoraHasta']); // hh:mm:ss
							$horaHasta=$horaHasta[0].':'.$horaHasta[1].' hs'; // hh:mm:ss
							$hora=$horaDesde.' - '.$horaHasta;
						}
						elseif(@$mostrarArticulo['OfertaHora']==0) { $horaChecked2='checked'; }
						else { $horaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaCant']==1) { $cantChecked1='checked'; }
						elseif(@$mostrarArticulo['OfertaCant']==0) { $cantChecked2='checked'; }
						else { $cantChecked2='checked'; }
						if(@$mostrarArticulo['producto']==1) { $productoChecked1='checked'; }
						elseif(@$mostrarArticulo['producto']==0) { $productoChecked2='checked'; }
						else { $productoChecked1='checked'; }
						if(@$mostrarArticulo['activo']==1) { $activoChecked1='checked'; }
						elseif(@$mostrarArticulo['activo']==0) { $activoChecked2='checked'; }
						else { $activoChecked1='checked'; }
			   $contenido.='
					</select>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Dias</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
							
								<input type="radio" name="ofertaDia" value="1" '.@$diaChecked1.' tabindex="9"> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaDia" value="0" '.@$diaChecked2.' tabindex="10"> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Fecha Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input name="ofertaDiaDesdeHasta" id="ofertaDiaDesdeHasta" class="form-control" type="text" data-mask="99/99/9999 - 99/99/9999" value="'.@$dia.'" tabindex="11">
						<span class="input-group-addon"><span class="glyphicon glyphicon-calendar"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Horas</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="ofertaHora" value="1" '.@$horaChecked1.' tabindex="12"> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaHora" value="0" '.@$horaChecked2.' tabindex="13"> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Horario Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input name="ofertaHoraDesdeHasta" id="ofertaHoraDesdeHasta" class="form-control" type="text" value="'.@$hora.'" data-mask="99:99 hs - 99:99 hs" tabindex="14">
						<span class="input-group-addon"><span class="glyphicon glyphicon-time"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Cantidad</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="ofertaCant" value="1" '.@$cantChecked1.' tabindex="15"> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaCant" value="0" '.@$cantChecked2.' tabindex="16"> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Cantidad</label>
				<div class="col-lg-8">
					<input name="ofertaCantN" id="ofertaCantN" class="form-control" value="'.@$mostrarArticulo['OfertaCantN'].'" type="text"  tabindex="17">
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Unidades por Bulto</label>
				<div class="col-lg-8">
					<input name="uBulto" id="uBulto" class="form-control" value="'.@$mostrarArticulo['uBulto'].'" type="text" disabled>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Producto/Servicio</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-6">
								<input type="radio" name="producto" value="1" disabled '.@$productoChecked1.'> Producto
							</div>
							<div class="col-lg-6">
								<input type="radio" name="producto" value="0" disabled '.@$productoChecked2.'> Servicio
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Activo</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="activo" value="1" disabled '.@$activoChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="activo" value="0" disabled '.@$activoChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<br>
			<br>
			<div class="form-group">
				<label class="control-label col-lg-4"></label>
				<div class="col-lg-4">
					<input name="deshacer" id="deshacer" type="reset" class="form-control btn btn-default" value="Deshacer">
				</div>
				<div class="col-lg-4">
					<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Editar Articulo" tabindex="18">
				</div>
			</div>
		</div>
	</form>
	';	
		}
		else { 
			$contenido.='<div class="col-lg-12">'.$mensaje.'</div>';
		}
	}
	elseif (@$_GET['opc']=='cambiarCodigo') {
		if(isset($_POST['id'])){
			$nuevoCodigo=$_POST['nuevoCodigo'];
			$consultarCodigo=mysqli_num_rows(mysqli_query($conexion,"SELECT * FROM articulos WHERE barra='$nuevoCodigo'"));
			if($consultarCodigo!=0) {
				//Si el Codigo de Barras existe, mostramos error
				$editar=FALSE;
				$articulo=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM articulos WHERE barra='$nuevoCodigo'"));
				$mensaje='
					<div class="alert alert-danger">
						El Código nuevo ya existe para otro artículo: <strong><a href="index.php?menu=articulos&opc=nuevo&id='.$nuevoCodigo.'">'.$articulo[0].'</a></strong>. <a href="javascript:window.history.go(-1)">Volver.</a>
					</div>';
			}
			else {
				//Obtenemos Datos
				$id=$_POST['id'];
				$codigo=$_POST['codigo'];
				$nombre=$_POST['nombre'];
				$nombreOferta=$_POST['nombreOferta'];
				$lista=$_POST['lista'];
				$dtoGral=$_POST['dtoGral'];
				$costo=$_POST['costo'];
				$costoOferta=$_POST['costoOferta'];
				$precio=$_POST['precio'];
				$precioOferta=$_POST['precioOferta'];
				$precioCant=$_POST['precioCant'];
				$precioEmp=$_POST['precioEmp'];
				$existencia=$_POST['existencia'];
				$existenciaMinima=$_POST['existenciaMinima'];
				$reposicion=$_POST['reposicion'];
				$caja=$_POST['caja'];
				$proveedor=$_POST['proveedor'];
				$marca=$_POST['marca'];
				$grupo=$_POST['grupo'];
				$OfertaDia=$_POST['OfertaDia'];
				$OfertaDiaDesde=$_POST['OfertaDiaDesde'];
				$OfertaDiaHasta=$_POST['OfertaDiaHasta'];
				$OfertaHora=$_POST['OfertaHora'];
				$OfertaHoraDesde=$_POST['OfertaHoraDesde'];
				$OfertaHoraHasta=$_POST['OfertaHoraHasta'];
				$OfertaCant=$_POST['OfertaCant'];
				$OfertaCantN=$_POST['OfertaCantN'];
				$OfertaCant=$_POST['OfertaCant'];
				$producto=$_POST['producto'];
				$activo=$_POST['activo'];
				$uBulto=$_POST['uBulto'];
				//Generamos las consultas para crear un nuevo articulo y eliminar el anterior
				$crearArticulo="INSERT INTO articulos 
				(barra,codigo,nombre,nombreOferta,lista,dtoGral,costo,costoOferta,precio,precioOferta,precioCant,precioEmp,existencia,existenciaMinima,reposicion,caja,proveedor,marca,grupo,OfertaDia,OfertaDiaDesde,OfertaDiaHasta,OfertaHora,OfertaHoraHasta,OfertaHoraDesde,OfertaCant,OfertaCantN,activo,producto,uBulto) 
				VALUES 
				('$nuevoCodigo','$codigo','$nombre','$nombreOferta','$lista','$dtoGral','$costo','$costoOferta','$precio','$precioOferta','$precioCant','$precioEmp','$existencia','$existenciaMinima','$reposicion','$caja','$proveedor','$marca','$grupo','$OfertaDia','$OfertaDiaDesde','$OfertaDiaHasta','$OfertaHora','$OfertaHoraHasta','$OfertaHoraDesde','$OfertaCant','$OfertaCantN','$activo','$producto','$uBulto')";
				$eliminarArticulo="UPDATE articulos SET activo='0', existencia='0' WHERE ID='$id'";
				if(mysqli_query($conexion,$crearArticulo)) {
					if(mysqli_query($conexion,$eliminarArticulo)) {
						$editar=FALSE;
						$mensaje='
							<div class="alert alert-success">
								El código del artículo <strong>'.$nombre.'</strong> se modificó correctamente. <a href="javascript:window.history.go(-2)">Volver.</a>
							</div>';				
					}
					else {
						$editar=FALSE;
						$mensaje='
							<div class="alert alert-danger">
								Ocurrió un error al intentar cambiar el código, la consulta ejecutada fue :<br>
							<strong>'.$eliminarArticulo.'</strong>. <a href="javascript:window.history.go(-1)">Volver.</a>
							</div>';
					}
				}
				else {
					$editar=FALSE;
					$mensaje='
						<div class="alert alert-danger">
							Ocurrió un error al intentar cambiar el código, la consulta ejecutada fue :<br>
						<strong>'.$crearArticulo.'</strong>. <a href="javascript:window.history.go(-1)">Volver.</a>
						</div>';
				}
			}
		}
		elseif(isset($_GET['id'])){
			$id=$_GET['id'];
			$buscarArticulo=mysqli_query($conexion,"SELECT * FROM articulos WHERE ID='$id'");
			if(mysqli_num_rows($buscarArticulo)==1) {
				$mostrarArticulo=mysqli_fetch_assoc($buscarArticulo);
				$editar=TRUE;
				$mensaje='
					<div class="alert alert-danger">
						Estás a punto de cambiar el código de barras del artículo '.$mostrarArticulo['nombre'].' ('.str_pad($mostrarArticulo['ID'],4,"0",STR_PAD_LEFT).'). <br>
						Esto creará un artículo idéntico con un nuevo ID, pero conservando todas las propiedades. El cambio es <strong>irreversible</strong>.
					</div>';
			}
			else { 
				$mensaje='
					<div class="alert alert-danger">
						El numero de Articulo no se encuentra en la Base de Datos. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				$editar=FALSE;
			}
		}
		else {
				$mensaje='
					<div class="alert alert-danger">
						No se ha definido un ID para modificar. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				$editar=FALSE;
		}
		if (@$editar==TRUE) { 
	$contenido.='<div class="col-lg-12">'.$mensaje.'</div>
	<form class="form-horizontal" name="articulos" id="articulos" method="post" action="index.php?menu=articulos&opc=cambiarCodigo&id='.$id.'" autocomplete="off">
		<input type="hidden" name="id" id="id" value="'.@$mostrarArticulo['ID'].'">
		<input type="hidden" name="barra" id="barra" value="'.@$mostrarArticulo['barra'].'">
		<input type="hidden" name="codigo" id="codigo" value="'.@$mostrarArticulo['codigo'].'">
		<input type="hidden" name="nombre" id="nombre" value="'.@$mostrarArticulo['nombre'].'">
		<input type="hidden" name="nombreOferta" id="nombreOferta" value="'.@$mostrarArticulo['nombreOferta'].'">
		<input type="hidden" name="lista" id="lista" value="'.@$mostrarArticulo['lista'].'">
		<input type="hidden" name="dtoGral" id="dtoGral" value="'.@$mostrarArticulo['dtoGral'].'">
		<input type="hidden" name="costo" id="costo" value="'.@$mostrarArticulo['costo'].'">
		<input type="hidden" name="costoOferta" id="costoOferta" value="'.@$mostrarArticulo['costoOferta'].'">
		<input type="hidden" name="precio" id="precio" value="'.@$mostrarArticulo['precio'].'">
		<input type="hidden" name="precioOferta" id="precioOferta" value="'.@$mostrarArticulo['precioOferta'].'">
		<input type="hidden" name="precioCant" id="precioCant" value="'.@$mostrarArticulo['precioCant'].'">
		<input type="hidden" name="precioEmp" id="precioEmp" value="'.@$mostrarArticulo['precioEmp'].'">
		<input type="hidden" name="existencia" id="existencia" value="'.@$mostrarArticulo['existencia'].'">
		<input type="hidden" name="existenciaMinima" id="existenciaMinima" value="'.@$mostrarArticulo['existenciaMinima'].'">
		<input type="hidden" name="reposicion" id="reposicion" value="'.@$mostrarArticulo['reposicion'].'">
		<input type="hidden" name="caja" id="caja" value="'.@$mostrarArticulo['caja'].'">
		<input type="hidden" name="proveedor" id="proveedor" value="'.@$mostrarArticulo['proveedor'].'">
		<input type="hidden" name="marca" id="marca" value="'.@$mostrarArticulo['marca'].'">
		<input type="hidden" name="grupo" id="grupo" value="'.@$mostrarArticulo['grupo'].'">
		<input type="hidden" name="OfertaDia" id="OfertaDia" value="'.@$mostrarArticulo['OfertaDia'].'">
		<input type="hidden" name="OfertaDiaDesde" id="OfertaDiaDesde" value="'.@$mostrarArticulo['OfertaDiaDesde'].'">
		<input type="hidden" name="OfertaDiaHasta" id="OfertaDiaHasta" value="'.@$mostrarArticulo['OfertaDiaHasta'].'">
		<input type="hidden" name="OfertaHora" id="OfertaHora" value="'.@$mostrarArticulo['OfertaHora'].'">
		<input type="hidden" name="OfertaHoraDesde" id="OfertaHoraDesde" value="'.@$mostrarArticulo['OfertaHoraDesde'].'">
		<input type="hidden" name="OfertaHoraHasta" id="OfertaHoraHasta" value="'.@$mostrarArticulo['OfertaHoraHasta'].'">
		<input type="hidden" name="OfertaCant" id="OfertaCant" value="'.@$mostrarArticulo['OfertaCant'].'">
		<input type="hidden" name="OfertaCantN" id="OfertaCantN" value="'.@$mostrarArticulo['OfertaCantN'].'">
		<input type="hidden" name="producto" id="producto" value="'.@$mostrarArticulo['producto'].'">
		<input type="hidden" name="activo" id="activo" value="'.@$mostrarArticulo['activo'].'">
		<input type="hidden" name="uBulto" id="uBulto" value="'.@$mostrarArticulo['uBulto'].'">
		<div class="col-lg-6">	
			<div class="form-group">
				<label for="id" class="control-label col-lg-4">ID</label>
				<div class="col-lg-8">
					<input type="text" value="'.@$mostrarArticulo['ID'].'" class="form-control" disabled>
				</div>
			</div>
			<div class="form-group">
				<label for="barra" class="control-label col-lg-4">Codigo</label>
				<div class="col-lg-8">
					<input type="text" value="'.@$mostrarArticulo['barra'].'" class="form-control" disabled>
				</div>
			</div>
			<div class="form-group">
				<label for="codigo" class="control-label col-lg-4">Codigo Interno</label>
				<div class="col-lg-8">
					<input type="text" value="'.@$mostrarArticulo['codigo'].'" class="form-control" disabled>
				</div>
			</div>
			<div class="form-group">
				<label for="nombre" class="control-label col-lg-4">Nombre</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombre'].'" disabled>
				</div>
			</div>
			<div class="form-group">
				<label for="nombreOferta" class="control-label col-lg-4">Nombre Oferta</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombreOferta'].'" disabled>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="lista" class="control-label col-lg-4">Precio Costo (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['lista'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="dtoGral" class="control-label col-lg-4">Descuento</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['dtoGral'].'" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;">%</span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costo" class="control-label col-lg-4">Precio Costo (Nominal)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['costo'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costoOferta" class="control-label col-lg-4">Precio Costo (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['costoOferta'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="precio" class="control-label col-lg-4">Precio Venta (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['precio'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioOferta" class="control-label col-lg-4">Precio Venta (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['precioOferta'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioCant" class="control-label col-lg-4">Precio Venta (Cant)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['precioCant'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioEmp" class="control-label col-lg-4">Precio Venta (Empl)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['precioEmp'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="existencia" class="control-label col-lg-4">Existencias</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['existencia'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="existenciaMinima" class="control-label col-lg-4">Existencia Minima</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['existenciaMinima'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="reposicion" class="control-label col-lg-4">Reposicion</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$mostrarArticulo['reposicion'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
		</div>
		<div class="col-lg-6">	
			<div class="form-group">
				<label for="reposicion" class="control-label col-lg-4">Nuevo Codigo</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="" name="nuevoCodigo" id="nuevoCodigo" autofocus>
						<span class="input-group-addon"><i class="fa fa-barcode"></i></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Caja</label>
				<div class="col-lg-8">
					<select class="form-control chzn-select" disabled>';
						$obtenerCaja=mysqli_query($conexion,"SELECT id,nombre FROM caja ORDER BY nombre");
						while($mostrarCaja=mysqli_fetch_assoc($obtenerCaja)) {
							if(@$mostrarArticulo['caja']==$mostrarCaja['id']) {
								$contenido.='
						<option selected value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Proveedor</label>
				<div class="col-lg-8">
					<select class="form-control chzn-select" disabled>';
						$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
						while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
							if(@$mostrarArticulo['proveedor']==$mostrarProveedor['id']) {
								$contenido.='
						<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Marca</label>
				<div class="col-lg-8">
					<select class="form-control chzn-select" disabled>';
						$obtenerMarca=mysqli_query($conexion,"SELECT id,nombre FROM marcas ORDER BY nombre");
						while($mostrarMarca=mysqli_fetch_assoc($obtenerMarca)) {
							if(@$mostrarArticulo['marca']==$mostrarMarca['id']) {
								$contenido.='
						<option selected value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Grupo</label>
				<div class="col-lg-8">
					<select class="form-control chzn-select" disabled>';
						$obtenerGrupo=mysqli_query($conexion,"SELECT id,nombre FROM grupos ORDER BY nombre");
						while($mostrarGrupo=mysqli_fetch_assoc($obtenerGrupo)) {
							if(@$mostrarArticulo['grupo']==$mostrarGrupo['id']) {
								$contenido.='
						<option selected value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}	
						}
						if(@$mostrarArticulo['OfertaDia']==1) { 
							$diaChecked1='checked'; 
							$diaDesde=explode("-",$mostrarArticulo['OfertaDiaDesde']); // aaaa-mm-dd
							$diaDesde=$diaDesde[2].'/'.$diaDesde[1].'/'.$diaDesde[0]; // dd/mm/aaaa
							$diaHasta=explode("-",$mostrarArticulo['OfertaDiaHasta']); // aaaa-mm-dd
							$diaHasta=$diaHasta[2].'/'.$diaHasta[1].'/'.$diaHasta[0]; // dd/mm/aaaa
							$dia=$diaDesde.' - '.$diaHasta;
						}
						elseif(@$mostrarArticulo['OfertaDia']==0) { $diaChecked2='checked'; }
						else { $diaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaHora']==1) { 
							$horaChecked1='checked'; 
							$horaDesde=explode(":",$mostrarArticulo['OfertaHoraDesde']); // hh:mm:ss
							$horaDesde=$horaDesde[0].':'.$horaDesde[1].' hs'; //  hh:mm:ss
							$horaHasta=explode(":",$mostrarArticulo['OfertaHoraHasta']); // hh:mm:ss
							$horaHasta=$horaHasta[0].':'.$horaHasta[1].' hs'; // hh:mm:ss
							$hora=$horaDesde.' - '.$horaHasta;
						}
						elseif(@$mostrarArticulo['OfertaHora']==0) { $horaChecked2='checked'; }
						else { $horaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaCant']==1) { $cantChecked1='checked'; }
						elseif(@$mostrarArticulo['OfertaCant']==0) { $cantChecked2='checked'; }
						else { $cantChecked2='checked'; }
						if(@$mostrarArticulo['producto']==1) { $productoChecked1='checked'; }
						elseif(@$mostrarArticulo['producto']==0) { $productoChecked2='checked'; }
						else { $productoChecked1='checked'; }
						if(@$mostrarArticulo['activo']==1) { $activoChecked1='checked'; }
						elseif(@$mostrarArticulo['activo']==0) { $activoChecked2='checked'; }
						else { $activoChecked1='checked'; }
			   $contenido.='
					</select>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Dias</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
							
								<input type="radio" name="ofertaDia" value="1" '.@$diaChecked1.' disabled> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaDia" value="0" '.@$diaChecked2.' disabled> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Fecha Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" data-mask="99/99/9999 - 99/99/9999" value="'.@$dia.'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-calendar"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Horas</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" value="1" '.@$horaChecked1.' disabled> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" value="0" '.@$horaChecked2.' disabled> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Horario Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input class="form-control" type="text" value="'.@$hora.'" data-mask="99:99 hs - 99:99 hs" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-time"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Cantidad</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" value="1" '.@$cantChecked1.' disabled> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" value="0" '.@$cantChecked2.' disabled> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Cantidad</label>
				<div class="col-lg-8">
					<input class="form-control" value="'.@$mostrarArticulo['OfertaCantN'].'" type="text" disabled>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Unidades por Bulto</label>
				<div class="col-lg-8">
					<input class="form-control" value="'.@$mostrarArticulo['uBulto'].'" type="text" disabled>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Producto/Servicio</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-6">
								<input type="radio" value="1" disabled '.@$productoChecked1.'> Producto
							</div>
							<div class="col-lg-6">
								<input type="radio" value="0" disabled '.@$productoChecked2.'> Servicio
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Activo</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input  type="radio" value="1" disabled '.@$activoChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" value="0" disabled '.@$activoChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<br>
			<br>
			<div class="form-group">
				<label class="control-label col-lg-4"></label>
				<div class="col-lg-4">
					<input name="deshacer" id="deshacer" type="reset" class="form-control btn btn-default" value="Deshacer">
				</div>
				<div class="col-lg-4">
					<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Cambiar Codigo" tabindex="18">
				</div>
			</div>
		</div>
	</form>
	';	
		}
		else { 
			$contenido.='<div class="col-lg-12">'.$mensaje.'</div>';
		}
	}
	elseif (@$_GET['opc']=='editar') {
		if(isset($_POST['id'])){
			//Editar Articulo
			if(@$_POST['accion']=='Editar Articulo') {
				//Datos del articulo
				$id=$_POST['id'];
				$barra=$_POST['barra'];
				$codigo=$_POST['codigo'];
				$nombre=ucwords($_POST['nombre']);
				$nombreOferta=ucwords($_POST['nombreOferta']);
				if(empty($_POST['existenciaMinima'])) { $_POST['existenciaMinima']='0'; }
				$existenciaMinima=$_POST['existenciaMinima'];
				if(empty($_POST['reposicion'])) { $_POST['reposicion']='0'; }
				$reposicion=$_POST['reposicion'];
				if(empty($_POST['uBulto'])) { $_POST['uBulto']='0'; }
				$uBulto=$_POST['uBulto'];
				$activo=$_POST['activo'];
				$producto=$_POST['producto'];
				$tolerancia='0.00';
				$caja=$_POST['caja'];
				$proveedor=$_POST['proveedor'];
				$marca=$_POST['marca'];
				$grupo=$_POST['grupo'];

				// PRIMERO OBTENEMOS LOS DATOS INICIALES DEL ARTICULO
				$datosIniciales=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT * FROM articulos WHERE ID='$id'"));
				$fecha=date("Y-m-d H:i:s");
				$usuario=$_SESSION['login']['id'];
								
				$barraAnt=$datosIniciales['barra'];
				$codigoAnt=$datosIniciales['codigo'];
				$nombreAnt=$datosIniciales['nombre'];
				$nombreOfertaAnt=$datosIniciales['nombreOferta'];
				$listaAnt=$datosIniciales['lista'];
				$dtoGralAnt=$datosIniciales['dtoGral'];
				$costoAnt=$datosIniciales['costo'];
				$costoOfertaAnt=$datosIniciales['costoOferta'];
				$precioAnt=$datosIniciales['precio'];
				$precioOfertaAnt=$datosIniciales['precioOferta'];
				$precioCantAnt=$datosIniciales['precioCant'];
				$precioEmpAnt=$datosIniciales['precioEmp'];
				$existenciaAnt=$datosIniciales['existencia'];
				$existenciaMinimaAnt=$datosIniciales['existenciaMinima'];
				$reposicionAnt=$datosIniciales['reposicion'];
				$uBultoAnt=$datosIniciales['uBulto'];
				$activoAnt=$datosIniciales['activo'];
				$productoAnt=$datosIniciales['producto'];
				$toleranciaAnt='0.00';
				$cajaAnt=$datosIniciales['caja'];
				$proveedorAnt=$datosIniciales['proveedor'];
				$marcaAnt=$datosIniciales['marca'];
				$grupoAnt=$datosIniciales['grupo'];
				$ofertaDiaAnt=$datosIniciales['OfertaDia'];
				$ofertaDiaDesdeAnt=$datosIniciales['OfertaDiaDesde'];
				$ofertaDiaHastaAnt=$datosIniciales['OfertaDiaHasta'];
				$ofertaHoraAnt=$datosIniciales['OfertaHora'];
				$ofertaHoraDesdeAnt=$datosIniciales['OfertaHoraDesde'];
				$ofertaHoraHastaAnt=$datosIniciales['OfertaHoraHasta'];
				$ofertaCantAnt=$datosIniciales['OfertaCant'];
				$ofertaCantNAnt=$datosIniciales['OfertaCantN'];				
				
				$consultaArticulo="UPDATE articulos SET codigo='$codigo',nombre='$nombre', nombreOferta='$nombreOferta', caja='$caja', proveedor='$proveedor', marca='$marca', grupo='$grupo', existenciaMinima='$existenciaMinima', reposicion='$reposicion', uBulto='$uBulto', activo='$activo', producto='$producto' WHERE id='$id'";
				if($editarArticulo=mysqli_query($conexion,$consultaArticulo)) {
				/* if($editarArticulo=mysqli_query($conexion,"UPDATE articulos SET nombre='$nombre', proveedor='$proveedor', grupo='$grupo' WHERE id='$id'")) { */
					$mensaje='
					<div class="alert alert-success">
						El Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido editado correctamente. <a href="javascript:window.history.go(-2)">Volver.</a><br>
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al editar el Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.').  <a href="javascript:window.history.go(-2)">Volver.</a><br>
						'.$consultaArticulo.'
					</div>';
				}
			}
		}
		elseif(isset($_GET['id'])){
			$id=$_GET['id'];
			$buscarArticulo=mysqli_query($conexion,"SELECT * FROM articulos WHERE id='$id'");
			if(mysqli_num_rows($buscarArticulo)==1) {
				$mostrarArticulo=mysqli_fetch_assoc($buscarArticulo);
				$boton='
					<label class="control-label col-lg-4"></label>
					<div class="col-lg-4">
						<input name="deshacer" id="deshacer" type="reset" class="form-control btn btn-default" value="Deshacer">
					</div>
					<div class="col-lg-4">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Editar Articulo" tabindex="15">
					</div>';
				$editar=TRUE;
				$mensaje='
					<div class="alert alert-warning">
						Estás a punto de editar el articulo '.$mostrarArticulo['nombre'].' ('.str_pad($mostrarArticulo['ID'],4,"0",STR_PAD_LEFT).'). <br>
						Desde este panel se pueden modificar casi todos los aspectos del mismo, a excepción de los precios y existencias.
					</div>';
			}
			else { 
				$mensaje='
					<div class="alert alert-danger">
						El numero de Articulo no se encuentra en la Base de Datos. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				$editar=FALSE;
			}
		}
		else {
				$mensaje='
					<div class="alert alert-danger"> 
						No se ha definido un ID para editar. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				$editar=FALSE;
		}
		if (@$editar==TRUE) { 
	$contenido.='<div class="col-lg-12">'.$mensaje.'</div>
	<form class="form-horizontal" name="articulos" id="articulos" method="post" action="index.php?menu=articulos&opc=editar" autocomplete="off">
		<div class="col-lg-6">	
			<div class="form-group">
				<label for="id" class="control-label col-lg-4">ID</label>
				<div class="col-lg-8">
					<input type="text" id="id" name="id" value="'.@$mostrarArticulo['ID'].'" readonly class="form-control" '.@$disabled.'>
				</div>
			</div>
			<div class="form-group">
				<label for="barra" class="control-label col-lg-4">Codigo</label>
				<div class="col-lg-8">
					<input type="text" id="barra" name="barra" value="'.@$mostrarArticulo['barra'].'" readonly class="form-control" '.@$disabled.'>
				</div>
			</div>
			<div class="form-group">
				<label for="codigo" class="control-label col-lg-4">Codigo Interno</label>
				<div class="col-lg-8">
					<input type="text" id="codigo" name="codigo" value="'.@$mostrarArticulo['codigo'].'" class="form-control" '.@$disabled.' tabindex="1">
				</div>
			</div>
			<div class="form-group">
				<label for="nombre" class="control-label col-lg-4">Nombre</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombre'].'" id="nombre" name="nombre" autofocus  '.@$disabled.' tabindex="2">
				</div>
			</div>
			<div class="form-group">
				<label for="nombreOferta" class="control-label col-lg-4">Nombre Oferta</label>
				<div class="col-lg-8">
					<input class="form-control" type="text" value="'.@$mostrarArticulo['nombreOferta'].'" id="nombreOferta" name="nombreOferta" '.@$disabled.' tabindex="3">
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="lista" class="control-label col-lg-4">Precio Costo (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="lista" name="lista" class="form-control" type="text" value="'.@$mostrarArticulo['lista'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="dtoGral" class="control-label col-lg-4">Descuento</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="dtoGral" name="dtoGral" class="form-control" type="text" value="'.@$mostrarArticulo['dtoGral'].'" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;">%</span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costo" class="control-label col-lg-4">Precio Costo (Nominal)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="costo" name="costo" class="form-control" type="text" value="'.@$mostrarArticulo['costo'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="costoOferta" class="control-label col-lg-4">Precio Costo (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="costoOferta" name="costoOferta" class="form-control" type="text" value="'.@$mostrarArticulo['costoOferta'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="precio" class="control-label col-lg-4">Precio Venta (Lista)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precio" name="precio" class="form-control" type="text" value="'.@$mostrarArticulo['precio'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioOferta" class="control-label col-lg-4">Precio Venta (Oferta)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioOferta" name="precioOferta" class="form-control" type="text" value="'.@$mostrarArticulo['precioOferta'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioCant" class="control-label col-lg-4">Precio Venta (Cant)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioCant" name="precioCant" class="form-control" type="text" value="'.@$mostrarArticulo['precioCant'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="precioEmp" class="control-label col-lg-4">Precio Venta (Empl)</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="precioEmp" name="precioEmp" class="form-control" type="text" value="'.@$mostrarArticulo['precioEmp'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label for="existencia" class="control-label col-lg-4">Existencias</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="existencia" name="existencia" class="form-control" type="text" value="'.@$mostrarArticulo['existencia'].'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="existenciaMinima" class="control-label col-lg-4">Existencia Minima</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="existenciaMinima" name="existenciaMinima" class="form-control" type="text" value="'.@$mostrarArticulo['existenciaMinima'].'" '.@$disabled.' tabindex="4">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label for="reposicion" class="control-label col-lg-4">Reposicion</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input id="reposicion" name="reposicion" class="form-control" type="text" value="'.@$mostrarArticulo['reposicion'].'" '.@$disabled.' tabindex="5">
						<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
					</div>
				</div>
			</div>
		</div>
		<div class="col-lg-6">
				
			<div class="form-group">
				<label class="control-label col-lg-4">Caja</label>
				<div class="col-lg-8">
					<select name="caja" id="caja" class="form-control chzn-select" '.@$disabled.' tabindex="6">';
						$obtenerCaja=mysqli_query($conexion,"SELECT id,nombre FROM caja ORDER BY nombre");
						while($mostrarCaja=mysqli_fetch_assoc($obtenerCaja)) {
							if(@$mostrarArticulo['caja']==$mostrarCaja['id']) {
								$contenido.='
						<option selected value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarCaja['id'].'">'.$mostrarCaja['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Proveedor</label>
				<div class="col-lg-8">
					<select name="proveedor" id="proveedor" class="form-control chzn-select" '.@$disabled.' tabindex="7">';
						$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
						while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
							if(@$mostrarArticulo['proveedor']==$mostrarProveedor['id']) {
								$contenido.='
						<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Marca</label>
				<div class="col-lg-8">
					<select name="marca" id="marca" class="form-control chzn-select" '.@$disabled.' tabindex="8">';
						$obtenerMarca=mysqli_query($conexion,"SELECT id,nombre FROM marcas ORDER BY nombre");
						while($mostrarMarca=mysqli_fetch_assoc($obtenerMarca)) {
							if(@$mostrarArticulo['marca']==$mostrarMarca['id']) {
								$contenido.='
						<option selected value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarMarca['id'].'">'.$mostrarMarca['nombre'].'</option>';
							}	
						}
			   $contenido.='
					</select>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Grupo</label>
				<div class="col-lg-8">
					<select name="grupo" id="grupo" class="form-control chzn-select" '.@$disabled.' tabindex="9">';
						$obtenerGrupo=mysqli_query($conexion,"SELECT id,nombre FROM grupos ORDER BY nombre");
						while($mostrarGrupo=mysqli_fetch_assoc($obtenerGrupo)) {
							if(@$mostrarArticulo['grupo']==$mostrarGrupo['id']) {
								$contenido.='
						<option selected value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}
							else {
								$contenido.='
						<option value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
							}	
						}
						if(@$mostrarArticulo['OfertaDia']==1) { 
							$diaChecked1='checked'; 
							$diaDesde=explode("-",$mostrarArticulo['OfertaDiaDesde']); // aaaa-mm-dd
							$diaDesde=$diaDesde[2].'/'.$diaDesde[1].'/'.$diaDesde[0]; // dd/mm/aaaa
							$diaHasta=explode("-",$mostrarArticulo['OfertaDiaHasta']); // aaaa-mm-dd
							$diaHasta=$diaHasta[2].'/'.$diaHasta[1].'/'.$diaHasta[0]; // dd/mm/aaaa
							$dia=$diaDesde.' - '.$diaHasta;
						}
						elseif(@$mostrarArticulo['OfertaDia']==0) { $diaChecked2='checked'; }
						else { $diaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaHora']==1) { 
							$horaChecked1='checked'; 
							$horaDesde=explode(":",$mostrarArticulo['OfertaHoraDesde']); // hh:mm:ss
							$horaDesde=$horaDesde[0].':'.$horaDesde[1].' hs'; //  hh:mm:ss
							$horaHasta=explode(":",$mostrarArticulo['OfertaHoraHasta']); // hh:mm:ss
							$horaHasta=$horaHasta[0].':'.$horaHasta[1].' hs'; // hh:mm:ss
							$hora=$horaDesde.' - '.$horaHasta;
						}
						elseif(@$mostrarArticulo['OfertaHora']==0) { $horaChecked2='checked'; }
						else { $horaChecked2='checked'; }
						if(@$mostrarArticulo['OfertaCant']==1) { $cantChecked1='checked'; }
						elseif(@$mostrarArticulo['OfertaCant']==0) { $cantChecked2='checked'; }
						else { $cantChecked2='checked'; }
						if(@$mostrarArticulo['producto']==1) { $productoChecked1='checked'; }
						elseif(@$mostrarArticulo['producto']==0) { $productoChecked2='checked'; }
						else { $productoChecked1='checked'; }
						if(@$mostrarArticulo['activo']==1) { $activoChecked1='checked'; }
						elseif(@$mostrarArticulo['activo']==0) { $activoChecked2='checked'; }
						else { $activoChecked1='checked'; }
			   $contenido.='
					</select>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Dias</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
							
								<input type="radio" name="ofertaDia" value="1" '.@$disabled.' '.@$diaChecked1.' disabled> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaDia" value="0" '.@$disabled.' '.@$diaChecked2.' disabled> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Fecha Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input name="ofertaDiaDesdeHasta" id="ofertaDiaDesdeHasta" class="form-control" type="text" data-mask="99/99/9999 - 99/99/9999" value="'.@$dia.'" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-calendar"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Horas</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="ofertaHora" value="1" disabled '.@$horaChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaHora" value="0" disabled '.@$horaChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Horario Oferta</label>
				<div class="col-lg-8">
					<div class="input-group">
						<input name="ofertaHoraDesdeHasta" id="ofertaHoraDesdeHasta" class="form-control" type="text" value="'.@$hora.'" data-mask="99:99 hs - 99:99 hs" disabled>
						<span class="input-group-addon"><span class="glyphicon glyphicon-time"></span></span>
					</div>
				</div>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Oferta por Cantidad</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="ofertaCant" value="1" disabled '.@$cantChecked1.'> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="ofertaCant" value="0" disabled '.@$cantChecked2.'> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Cantidad</label>
				<div class="col-lg-8">
					<input name="ofertaCantN" id="ofertaCantN" class="form-control" value="'.@$mostrarArticulo['OfertaCantN'].'" type="text" disabled>
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Unidades por Bulto</label>
				<div class="col-lg-8">
					<input name="uBulto" id="uBulto" class="form-control" value="'.@$mostrarArticulo['uBulto'].'" type="text" '.@$disabled.' tabindex="10">
				</div>
			</div>
			<hr>
			<div class="form-group">
				<label class="control-label col-lg-4">Producto/Servicio</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-6">
								<input type="radio" name="producto" value="1" '.@$disabled.' '.@$productoChecked1.' tabindex="11"> Producto
							</div>
							<div class="col-lg-6">
								<input type="radio" name="producto" value="0" '.@$disabled.' '.@$productoChecked2.' tabindex="12"> Servicio
							</div>
						</div>
					</div>
				<label>
			</div>
			<div class="form-group">
				<label class="control-label col-lg-4">Activo</label>
					<div class="col-lg-8">
						<div class="checkbox">
							<div class="col-lg-4">
								<input type="radio" name="activo" value="1" '.@$disabled.' '.@$activoChecked1.'  tabindex="13"> Si
							</div>
							<div class="col-lg-4">
								<input type="radio" name="activo" value="0" '.@$disabled.' '.@$activoChecked2.'  tabindex="14"> No
							</div>
						</div>
					</div>
				<label>
			</div>
			<br>
			<br>
			<div class="form-group">
				'.$boton.'
			</div>
		</div>
	</form>';	
		}
		else { 
			$contenido.='<div class="col-lg-12">'.$mensaje.'</div>';
		}
	}
	elseif (@$_GET['opc']=='ver-todos') { 
		$contenido.='
		<div class="col-lg-12">
			<form name="filtro" id="filtro" method="get">
				<input type="hidden" name="menu" value="articulos">
				<input type="hidden" name="opc" value="ver-todos">
				<div class="col-lg-1"><strong>Filtrar: </strong></div>
				<div class="col-lg-4">
					<select name="proveedor" id="proveedor" class="form-select rounded-0" onchange="this.form.submit()">
						<option>Seleccionar...</option>';
							$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
							while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
								if(@$_GET['proveedor']==$mostrarProveedor['id']) {
									$contenido.='
							<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
								}
								else {
									$contenido.='
							<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
								}	
							}
			$contenido.='
					</select>
				</div>
			</form>
		</div>
		<div class="col-lg-12" style="height:25px;"><hr></div>
		<div class="col-lg-12">
				<form method="get" id="acciones" name="acciones">
					<input type="hidden" name="menu" value="articulos">
					<input type="hidden" name="opc" value="editarMasivo">
			<table id="dataTable" class="table table-bordered table-condensed table-hover table-striped">
				<thead>
					<tr>
						<th style="text-align:center;"><a style="color:green;" href="javascript:document.acciones.submit();"><i class="fa fa-dollar-sign"></i></a></th>
						<th>ID</th>
						<th>Un</th>
						<th>Nombre</th>
						<th>Lista</th>
						<th>Nominal</th>
						<th>Venta</th>
						<th style="min-width:85px;">Oferta</th>
						<th>Grupo</th>
						<th>Caja</th>
						<th>Marca</th>
						<th style="min-width:95px;">Acciones</th>
					</tr>
				</thead>
				<tbody>
 					';
		if(isset($_GET['proveedor'])) {
			$proveedor=$_GET['proveedor'];
			$buscarArticulos="SELECT * FROM articulos WHERE proveedor='$proveedor'";
		}
		else { $buscarArticulos="SELECT * FROM articulos WHERE activo=1 LIMIT 500"; }
		$ejecutar=mysqli_query($conexion,$buscarArticulos);
		while($mostrar=mysqli_fetch_assoc($ejecutar)) {
			if($mostrar['OfertaDia']==1) {
				$oferta=$mostrar['precioOferta']; 
				$tituloOferta=$mostrar['OfertaDiaDesde'].'-'.$mostrar['OfertaDiaHasta']; 
			}
			elseif($mostrar['OfertaCant']==1) { 
				$oferta=$mostrar['OfertaCantN'].' x $'.number_format(($mostrar['OfertaCantN']*$mostrar['precioCant']),2,".",""); 
				if($mostrar['OfertaHora']==1) { $tituloOferta=$mostrar['OfertaHoraDesde'].'-'.$mostrar['OfertaHoraHasta']; }
				else { $tituloOferta=''; }
			}
			else {
				$oferta='-';
				$tituloOferta='';
			}
			$idProv=$mostrar['proveedor'];
			$prov=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM proveedores WHERE id='$idProv'"))[0] ?? "";
			$idGrupo=$mostrar['grupo'];
			$grupo=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM grupos WHERE id='$idGrupo'"))[0] ?? "";
			$idCaja=$mostrar['caja'];
			$caja=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM caja WHERE id='$idCaja'"))[0] ?? "";
			$idMarca=$mostrar['marca'];
			$marca=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM marcas WHERE id='$idMarca'"))[0] ?? "";
			$pBulto=$mostrar['lista']*$mostrar['uBulto'];
			if($mostrar['activo']==0) { $color='style="background-color:orange;"'; }
			else { $color=''; }
			$contenido.='
					<tr '.$color.'>
						<td><input type="checkbox" name="id[]" value="'.$mostrar['ID'].'"></td>
						<td title="'.$mostrar['barra'].'">'.str_pad(@$mostrar['ID'],4,"0",STR_PAD_LEFT).'</td>
						<td title="Minimo: '.$mostrar['existenciaMinima'].'">'.$mostrar['existencia'].'</td>
						<td title="Proveedor: '.$prov.'"><a href="index.php?menu=articulos&opc=editar&id='.$mostrar['ID'].'">'.$mostrar['nombre'].'</a></td>
						<td style="text-align:right;" title="Bulto: $'.$pBulto.' / '.$mostrar['uBulto'].' un">$'.$mostrar['lista'].'</td>
						<td style="text-align:right;" title="'.$mostrar['dtoGral'].'% Descuento">$'.$mostrar['costo'].'</td>
						<td style="text-align:right;">$'.$mostrar['precio'].'</td>
						<td title="'.@$tituloOferta.'">'.@$oferta.'</td>
						<td>'.$grupo.'</td>
						<td>'.$caja.'</td>
						<td>'.$marca.'</td>
						<td><a href="index.php?menu=articulos&opc=editar&id='.$mostrar['ID'].'" style="color:blue;" title="Editar Articulo"><i class="fas fa-pen"></i></a> &nbsp;';
			if($mostrar['activo']==1) { $contenido.='
						<a href="index.php?menu=articulos&opc=eliminar&id='.$mostrar['ID'].'" style="color:red;" title="Eliminar Articulo"><i class="fas fa-trash"></i></a>'; 
			}
			else {		$contenido.='
						<a href="index.php?menu=articulos&opc=restaurar&id='.$mostrar['ID'].'" style="color:green;" title="Restaurar Articulo"><i class="fas fa-undo-alt"></i></a>';
			}
			$contenido.='
						&nbsp; <a href="index.php?menu=articulos&opc=editarPrecio&id='.$mostrar['ID'].'" style="color:DarkOliveGreen;" title="Editar Precios"><i class="fas fa-dollar-sign"></i></a>
						&nbsp; <a href="index.php?menu=articulos&opc=cambiarCodigo&id='.$mostrar['ID'].'" style="color:black;" title="Cambiar Codigo"><i class="fas fa-barcode"></i></a></td>
					</tr>';
		}
					
				$contenido.='</form></tbody>
			</table>
		</div>';
	}
	elseif (@$_GET['opc']=='combos') {
		if(isset($_GET['eliminarCombo'])) {
			$combo=$_GET['eliminarCombo'];
			$_SESSION['combo']['id']=$combo;
			$consulta=mysqli_query($conexion,"SELECT * FROM combos WHERE id='$combo'");
			if(mysqli_num_rows($consulta)!=0) {
				$combo=mysqli_fetch_assoc($consulta);
				$barra1=$combo['art1'];
				$barra2=$combo['art2'];
				$articulo1=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT * FROM articulos WHERE barra='$barra1'"));
				$articulo2=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT * FROM articulos WHERE barra='$barra2'"));
				$precio1=$articulo1['precio'].' ('.$articulo1['costo'].')';
				$precio2=$articulo2['precio'].' ('.$articulo2['costo'].')';
				$_SESSION['combo'][0]=array('barra' => $barra1, 'nombre' => $articulo1['nombre'], 'precio' => $precio1, 'precioC' => $articulo1['costo'], 'precioV' => $articulo1['precio'], 'cantidad' => $combo['cant1']);	
				$_SESSION['combo'][1]=array('barra' => $barra2, 'nombre' => $articulo2['nombre'], 'precio' => $precio2, 'precioC' => $articulo2['costo'], 'precioV' => $articulo2['precio'], 'cantidad' => $combo['cant2']);	
				$_SESSION['combo']['precio']=$combo['precio'];
				$_SESSION['combo']['nombre']=$combo['nombre'];
				$_SESSION['combo']['estado']='eliminar';
				$_SESSION['combo']['horario']=substr($combo['horario1'],0,5).' hs - '.substr($combo['horario2'],0,5).' hs';
			}
		}
		if(isset($_GET['editarCombo'])) {
			$combo=$_GET['editarCombo'];
			$_SESSION['combo']['id']=$combo;
			$consulta=mysqli_query($conexion,"SELECT * FROM combos WHERE id='$combo'");
			if(mysqli_num_rows($consulta)!=0) {
				$combo=mysqli_fetch_assoc($consulta);
				$barra1=$combo['art1'];
				$barra2=$combo['art2'];
				$articulo1=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT * FROM articulos WHERE barra='$barra1'"));
				$articulo2=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT * FROM articulos WHERE barra='$barra2'"));
				$precio1=$articulo1['precio'].' ('.$articulo1['costo'].')';
				$precio2=$articulo2['precio'].' ('.$articulo2['costo'].')';
				$_SESSION['combo'][0]=array('barra' => $barra1, 'nombre' => $articulo1['nombre'], 'precio' => $precio1, 'precioC' => $articulo1['costo'], 'precioV' => $articulo1['precio'], 'cantidad' => $combo['cant1']);	
				$_SESSION['combo'][1]=array('barra' => $barra2, 'nombre' => $articulo2['nombre'], 'precio' => $precio2, 'precioC' => $articulo2['costo'], 'precioV' => $articulo2['precio'], 'cantidad' => $combo['cant2']);	
				$_SESSION['combo']['precio']=$combo['precio'];
				$_SESSION['combo']['nombre']=$combo['nombre'];
				$_SESSION['combo']['estado']='editar';
				$_SESSION['combo']['horario']=substr($combo['horario1'],0,5).' hs - '.substr($combo['horario2'],0,5).' hs';
			}
		}
		if(@$_POST['crear']=='crear') {
			if (!empty($_POST['barra1']) && !empty($_POST['barra2'])) {
				$articulo1=$_POST['barra1'];
				$articulo2=$_POST['barra2'];
				$cantidad1=$_POST['cantidad1'];
				$cantidad2=$_POST['cantidad2'];
				$nombre=$_POST['nombreCombo'];
				$precio=$_POST['precioCombo'];
				$horario=$_POST['horarioCombo'];
				$horario=explode(" - ",$horario);
				$horario1=substr($horario[0],0,5).':00';
				$horario2=substr($horario[1],0,5).':00';
				$consultita="INSERT INTO combos (art1,cant1,art2,cant2,precio,nombre,horario1,horario2) VALUES ('$articulo1','$cantidad1','$articulo2','$cantidad2','$precio','$nombre','$horario1','$horario2')";
				if(mysqli_query($conexion,$consultita)) {
					unset($_SESSION['combo']);
				}
			}
		}
		if(@$_POST['crear']=='editar') {
			if (!empty($_POST['barra1']) && !empty($_POST['barra2'])) {
				$id=$_SESSION['combo']['id'];
				$articulo1=$_POST['barra1'];
				$articulo2=$_POST['barra2'];
				$cantidad1=$_POST['cantidad1'];
				$cantidad2=$_POST['cantidad2'];
				$nombre=$_POST['nombreCombo'];
				$precio=$_POST['precioCombo'];
				$horario=$_POST['horarioCombo'];
				$horario=explode(" - ",$horario);
				$horario1=substr($horario[0],0,5).':00';
				$horario2=substr($horario[1],0,5).':00';
				$consultita="UPDATE combos SET art1='$articulo1', cant1='$cantidad1', art2='$articulo2', cant2='$cantidad2', precio='$precio',nombre='$nombre',horario1='$horario1',horario2='$horario2' WHERE id='$id'";
				if(mysqli_query($conexion,$consultita)) {
					unset($_SESSION['combo']);
				}
				
			}
		}
		if(@$_POST['crear']=='eliminar') {
			$id=$_SESSION['combo']['id'];
			$consultita="UPDATE combos SET eliminado='1' WHERE id='$id'";
			echo $consultita;
			if(mysqli_query($conexion,$consultita)) {
				unset($_SESSION['combo']);
			}
		}
		if(isset($_GET['restaurarCombo'])) {
			$id=$_GET['restaurarCombo'];
			$consultita="UPDATE combos SET eliminado='0' WHERE id='$id'";
			if(mysqli_query($conexion,$consultita)) {
				unset($_SESSION['combo']);
			}
		}
		if((isset($_GET['agregar'])) && (!empty(@$_GET['agregar']))) {
			$barra=$_GET['agregar'];
			$agregar=mysqli_query($conexion,"SELECT * FROM articulos WHERE barra='$barra'");
			if(mysqli_num_rows($agregar)!=0) {
				$datos=mysqli_fetch_assoc($agregar);
				$nombre=$datos['nombre'];
				$precio=$datos['precio'].' ('.$datos['costo'].')';
				$precioC=$datos['costo'];
				$precioV=$datos['precio'];
				if(!isset($_SESSION['combo'][0])) {
					$_SESSION['combo'][0]=array('barra' => $barra, 'nombre' => $nombre, 'precio' => $precio, 'precioC' => $precioC, 'precioV' => $precioV, 'cantidad' => '1');
				}
				elseif(!isset($_SESSION['combo'][1])) {
					$_SESSION['combo'][1]=array('barra' => $barra, 'nombre' => $nombre, 'precio' => $precio, 'precioC' => $precioC, 'precioV' => $precioV, 'cantidad' => '1');
				}
				else {
					$errorMsj='No se pueden agregar mas articulos'; $error=TRUE;
				}
			}
		}
		if((isset($_GET['eliminar'])) && (!empty(@$_GET['eliminar']))) {
			if(@$_SESSION['combo'][0]['barra']==$_GET['eliminar']) {
				unset($_SESSION['combo'][0]);
			}
			elseif(@$_SESSION['combo'][1]['barra']==$_GET['eliminar']) {
				unset($_SESSION['combo'][1]);
			}
		}
		if(isset($_SESSION['combo'][0])) { $disabled1=''; } else { $disabled1='readonly'; } 
		if(isset($_SESSION['combo'][1])) { $disabled2=''; } else { $disabled2='readonly'; } 
		$contenido.='
		<div class="col-lg-4">
			<div class="well">
				<div id="add-event-form">
					<fieldset>
						<span class="help-block">Seleccionar Articulos:</span>
						<input name="buscarCombos" id="buscarCombos" class="form-control" placeholder="" type="text" autofocus onKeyUp="combos();" onfocus="calcularCombo();" autofocus tabindex="1"> 
						<input name="filtrado" id="filtrado" class="form-control" placeholder="" type="hidden" value="art">
					</fieldset>
				</div>
			</div>
			<div id="resultadoCombos"></div>
		</div>
		<div class="col-lg-8">
			<form name="armarCombo" id="armarCombo" method="post" action="index.php?menu=articulos&opc=combos" autocomplete="off">
				<div class="form-group">
				<label for="id" class="control-label col-lg-2">Codigo</label>
				<div class="col-lg-4">
					<div class="input-group">
						<input type="text" id="barra1" name="barra1" value="'.@$_SESSION['combo'][0]['barra'].'" readonly class="form-control">';
					if(isset($_GET['editarCombo'])) {
						$contenido.='<span class="input-group-addon"><a href="index.php?menu=articulos&opc=combos&editarCombo='.@$_SESSION['combo']['id'].'&eliminar='.@$_SESSION['combo'][0]['barra'].'"><span style="color:red" class="glyphicon glyphicon-trash"></span></a></span>';
					}
					elseif(isset($_GET['eliminarCombo'])) {
						$contenido.='<span class="input-group-addon"><a href="index.php?menu=articulos&opc=combos&eliminarCombo='.@$_SESSION['combo']['id'].'&eliminar='.@$_SESSION['combo'][0]['barra'].'"><span style="color:red" class="glyphicon glyphicon-trash"></span></a></span>';
					}
					else {
						$contenido.='<span class="input-group-addon"><a href="index.php?menu=articulos&opc=combos&editarCombo='.@$_SESSION['combo']['id'].'&eliminar='.@$_SESSION['combo'][0]['barra'].'"><span style="color:red" class="glyphicon glyphicon-trash"></span></a></span>';
					}
					$contenido.= '	
					</div>
				</div>
				<div class="form-group">
					<label for="id" class="control-label col-lg-2">Codigo</label>
					<div class="col-lg-4">
						<div class="input-group">
							<input type="text" id="barra2" name="barra2" value="'.@$_SESSION['combo'][1]['barra'].'" readonly class="form-control">';
					if(isset($_GET['editarCombo'])) {
						$contenido.='<span class="input-group-addon"><a href="index.php?menu=articulos&opc=combos&editarCombo='.@$_SESSION['combo']['id'].'&eliminar='.@$_SESSION['combo'][1]['barra'].'"><span style="color:red" class="glyphicon glyphicon-trash"></span></a></span>';
					}
					elseif(isset($_GET['eliminarCombo'])) {
						$contenido.='<span class="input-group-addon"><a href="index.php?menu=articulos&opc=combos&eliminarCombo='.@$_SESSION['combo']['id'].'&eliminar='.@$_SESSION['combo'][1]['barra'].'"><span style="color:red" class="glyphicon glyphicon-trash"></span></a></span>';
					}
					else {
						$contenido.='<span class="input-group-addon"><a href="index.php?menu=articulos&opc=combos&editarCombo='.@$_SESSION['combo']['id'].'&eliminar='.@$_SESSION['combo'][1]['barra'].'"><span style="color:red" class="glyphicon glyphicon-trash"></span></a></span>';
					}
					$contenido.= '
						</div>
					</div>
				</div>
				<div class="form-group">
					<label for="nombre" class="control-label col-lg-2">Nombre</label>
					<div class="col-lg-4">
						<input class="form-control" type="text" value="'.@$_SESSION['combo'][0]['nombre'].'" readonly id="nombre1" name="nombre1">
					</div>
				</div>
				<div class="form-group">
					<label for="nombre" class="control-label col-lg-2">Nombre</label>
					<div class="col-lg-4">
						<input class="form-control" type="text" value="'.@$_SESSION['combo'][1]['nombre'].'" readonly id="nombre2" name="nombre2">
					</div>
				</div>
				<div class="form-group">
					<label for="nombreOferta" class="control-label col-lg-2">Precio</label>
					<div class="col-lg-4">
						<input type="hidden" id="precioC1" name="precioC1" value="'.@$_SESSION['combo'][0]['precioC'].'">
						<input type="hidden" id="precioV1" name="precioV1" value="'.@$_SESSION['combo'][0]['precioV'].'">
						<input class="form-control" type="text" value="'.@$_SESSION['combo'][0]['precio'].'" readonly id="precio1" name="precio1">
					</div>
				</div>
				<div class="form-group">
					<label for="nombreOferta" class="control-label col-lg-2">Precio</label>
					<div class="col-lg-4">
						<input type="hidden" id="precioC2" name="precioC2" value="'.@$_SESSION['combo'][1]['precioC'].'">
						<input type="hidden" id="precioV2" name="precioV2" value="'.@$_SESSION['combo'][1]['precioV'].'">
						<input class="form-control" type="text" value="'.@$_SESSION['combo'][1]['precio'].'" readonly id="precio2" name="precio2">
					</div>
				</div>
				<div class="form-group">
					<label for="nombreOferta" class="control-label col-lg-2">Cantidad</label>
					<div class="col-lg-4">
						<input class="form-control" type="number" value="'.@$_SESSION['combo'][0]['cantidad'].'" id="cantidad1" name="cantidad1" '.$disabled1.' onchange="calcularCombo();" onKeyUp="calcularCombo();" tabindex="2">
					</div>
				</div>
				<div class="form-group">
					<label for="nombreOferta" class="control-label col-lg-2">Cantidad</label>
					<div class="col-lg-4">
						<input class="form-control" type="number" value="'.@$_SESSION['combo'][1]['cantidad'].'" id="cantidad2" name="cantidad2" '.$disabled2.' onchange="calcularCombo();" onKeyUp="calcularCombo();" tabindex="3">
					</div>
				</div>
				<div class="col-lg-12"><hr></div>
				
				<div class="form-group">
					<div class="col-lg-1"></div>
					<label for="nombreOferta" class="control-label col-lg-5">Total :</label>
					<div class="col-lg-5">
						<div class="input-group">
							<input class="form-control" type="text" value="" id="totalCombo" name="totalCombo" readonly>
							<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
						</div>
					</div>
					<div class="col-lg-1">&nbsp;</div>
					<div class="col-lg-1">&nbsp;</div>
				</div>
				<div class="form-group">
					<div class="col-lg-1"></div>
					<label for="nombreOferta" class="control-label col-lg-5">Precio Combo :</label>
					<div class="col-lg-5">
						<div class="input-group">
							<input class="form-control" type="text" value="'.@$_SESSION['combo']['precio'].'" id="precioCombo" name="precioCombo" tabindex="4">
							<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
						</div>
					</div>
					<div class="col-lg-1">&nbsp;</div>
					<div class="col-lg-1">&nbsp;</div>
				</div>
				<div class="form-group">
					<div class="col-lg-1"></div>
					<label for="nombreOferta" class="control-label col-lg-5">Nombre Combo :</label>
					<div class="col-lg-5">
						<input class="form-control" type="text" value="'.@$_SESSION['combo']['nombre'].'" id="nombreCombo" name="nombreCombo" tabindex="5">
					</div>
					<div class="col-lg-1">&nbsp;</div>
					<div class="col-lg-1">&nbsp;</div>
				</div>
				<div class="form-group">
					<div class="col-lg-1">&nbsp;</div>
					<label class="control-label col-lg-5">Horario Oferta:</label>
					<div class="col-lg-5">
						<div class="input-group">
							<input name="horarioCombo" id="horarioCombo" class="form-control" type="text" value="'.@$_SESSION['combo']['horario'].'" data-mask="99:99 hs - 99:99 hs" tabindex="6">
							<span class="input-group-addon"><span class="glyphicon glyphicon-time"></span></span>
						</div>
					</div>
					<div class="col-lg-1">&nbsp;</div>
					<div class="col-lg-1">&nbsp;</div>
				</div>
				<label class="control-label col-lg-6"></label>
				<div class="col-lg-5">';
				if(isset($_GET['editarCombo'])) {
					$contenido.='<input name="crear" id="crear" type="hidden" class="form-control" value="editar">
					<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Editar Combo" tabindex="7">';
				}
				elseif(isset($_GET['eliminarCombo'])) {
					$contenido.='<input name="crear" id="crear" type="hidden" class="form-control" value="eliminar">
					<input name="accion" id="accion" type="submit" class="form-control btn btn-danger" value="Eliminar Combo" tabindex="7">';
				}
				else {
					$contenido.='<input name="crear" id="crear" type="hidden" class="form-control" value="crear">
					<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Crear Combo" tabindex="7">';
				}
				$contenido.='</div>
				<label class="control-label col-lg-1"></label>
			</form>
		</div>
	</div>
	<div class="col-lg-12"><hr></div>
	<div class="col-lg-12">
		<table class="table table-striped responsive-table table-hover table-bordered">
			<thead>
				<tr>
					<th>ID</th>
					<th>Articulo1</th>
					<th>Articulo2</th>
					<th>Precio</th>
					<th>Nombre</th>
					<th>Horario</th>
					<th colspan="2">Opciones</th>
				</tr>
			</thead>';
		$obtenerCombos=mysqli_query($conexion,"SELECT * FROM combos");
		while($mostrarCombos=mysqli_fetch_assoc($obtenerCombos)) {
			$barra1=$mostrarCombos['art1'];
			$barra2=$mostrarCombos['art2'];
			$nombreArt1=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM articulos WHERE barra='$barra1'"));
			$nombreArt2=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM articulos WHERE barra='$barra2'"));
			if($mostrarCombos['eliminado']==1) {
				$contenido.= '
					<tr style="background-color:orange;">
						<td>'.$mostrarCombos['id'].'</td>
						<td>'.$mostrarCombos['cant1'].' x '.$nombreArt1[0].'</td>
						<td>'.$mostrarCombos['cant2'].' x '.$nombreArt2[0].'</td>
						<td>'.$mostrarCombos['precio'].'</td>
						<td>'.$mostrarCombos['nombre'].'</td>
						<td>'.$mostrarCombos['horario1'].'hs - '.$mostrarCombos['horario2'].'hs</td>
						<td style="text-align:center;"><a href="index.php?menu=articulos&opc=combos&editarCombo='.$mostrarCombos['id'].'"><i style="color:blue" class="fa fa-edit"></i></a></th>
						<td style="text-align:center;"><a href="index.php?menu=articulos&opc=combos&restaurarCombo='.$mostrarCombos['id'].'"><i style="color:green" class="fa fa-undo"></i></a></th>
					</tr>';
			}
			else {
				$contenido.= '
					<tr>
						<td>'.$mostrarCombos['id'].'</td>
						<td>'.$mostrarCombos['cant1'].' x '.$nombreArt1[0].'</td>
						<td>'.$mostrarCombos['cant2'].' x '.$nombreArt2[0].'</td>
						<td>'.$mostrarCombos['precio'].'</td>
						<td>'.$mostrarCombos['nombre'].'</td>
						<td>'.$mostrarCombos['horario1'].'hs - '.$mostrarCombos['horario2'].'hs</td>
						<td style="text-align:center;"><a href="index.php?menu=articulos&opc=combos&editarCombo='.$mostrarCombos['id'].'"><i style="color:blue" class="fa fa-edit"></i></a></th>
						<td style="text-align:center;"><a href="index.php?menu=articulos&opc=combos&eliminarCombo='.$mostrarCombos['id'].'"><i style="color:red" class="fa fa-trash"></i></a></th>
					</tr>';
			}
		}	
		$contenido.= '</table></div>';
	}
	elseif (@$_GET['opc']=='stock') {
		$consulta=mysqli_query($conexion,"SELECT SUM(existencia) AS existencias, SUM(precio*existencia) AS precioExistencia, SUM(precioOferta*existencia) AS precioOferta, SUM(precioCant*existencia) AS precioCant, SUM(costo*existencia) AS precioCosto, SUM(lista*existencia) AS precioLista FROM articulos WHERE producto=1 AND activo=1");
		$resultado=mysqli_fetch_assoc($consulta);
		
		if(isset($_GET['proveedor'])) { 
			if($_GET['proveedor']=='*') { $proveedor=''; }
			else $proveedor='AND proveedor="'.$_GET['proveedor'].'"'; 
		}
		else $proveedor='';
		$consultaSinStock_="SELECT * FROM articulos WHERE existencia<=0 $proveedor AND producto=1 AND activo=1 LIMIT 150";
		$consultaSinStock=mysqli_query($conexion,$consultaSinStock_);
		$consultaBajoStock_="SELECT * FROM articulos WHERE existencia < existenciaMinima AND existencia > 0 $proveedor  AND producto=1 AND activo=1 LIMIT 150";
		$consultaBajoStock=mysqli_query($conexion,$consultaBajoStock_);
		$contenido.='
		<div class="col-lg-12">
			<table class="table table-striped responsive-table table-hover table-bordered">
				<tr>
					<td style="font-weight:bold;">Existencias Totales</td>
					<td>'.$resultado['existencias'].' articulos</td>
					<td style="font-weight:bold;">Total Precio Nominal</td>
					<td>$ '.$resultado['precioCosto'].'</td>
					<td style="font-weight:bold;">Total Precio Oferta</td>
					<td>$ '.$resultado['precioOferta'].'</td>
				</tr>
				<tr>
					<td style="font-weight:bold;">Total Precio Lista</td>
					<td>$ '.$resultado['precioLista'].'</td>
					<td style="font-weight:bold;">Total Precio Venta</td>
					<td>$ '.$resultado['precioExistencia'].'</td>
					<td style="font-weight:bold;">Total Precio Cantidad</td>
					<td>$ '.$resultado['precioCant'].'</td>
				</tr>
			</table>		
		</div>
		<div class="col-lg-6">
			<table class="table table-striped responsive-table table-hover table-bordered">
				<tr>
					<th style="text-decoration:italic">Productos sin Stock</th>
					<th colspan="2">
						<form method="get" action="" name="filtrarSinStock" id="filtrarSinStock">
							<input type="hidden" name="menu" value="articulos">
							<input type="hidden" name="opc" value="stock">
							<select name="proveedor" id="proveedor" class="form-control chzn-select" onchange="this.form.submit()">
							<option value="*">Todos</option>';
										$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
										while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
											if(@$_GET['proveedor']==$mostrarProveedor['id']) {
												$contenido.='
										<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
											}
											else {
												$contenido.='
										<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
											}	
										}
										if(isset($_GET['proveedor'])) { 
											$proveedor=$proveedor=$_GET['proveedor']; 
											$imprimir='onclick="imprimirArticulos(\'1\','.$proveedor.')"';
										}
										else { $imprimir=''; }			
							   $contenido.='
							</select>
						</form>
					</th>
				</tr>
				<tr>
					<th colspan="2">Acciones: </th>
					<th><a title="Imprimir Lista" '.$imprimir.'><i class="fa fa-print"></i></a></th>
				</tr>
				<tr>
					<th>Producto</th>
					<th>Minimo</th>
					<th>Reposicion</th>
				</tr>';
				while($resultadoSinStock=mysqli_fetch_assoc($consultaSinStock)) {
					$contenido.='
				<tr>
					<td>'.$resultadoSinStock['nombre'].'</td>
					<td>'.$resultadoSinStock['existenciaMinima'].'</td>
					<td>'.$resultadoSinStock['reposicion'].'</td>
				</tr>';
				}
		$contenido.='
			</table>
		</div>
		<div class="col-lg-6">
			<table class="table table-striped responsive-table table-hover table-bordered">
				<tr>
					<th style="text-decoration:italic">Productos por debajo del Minimo</th>
					<th colspan="2">
						<form method="get" action="" name="filtrarSinStock" id="filtrarSinStock">
							<input type="hidden" name="menu" value="articulos">
							<input type="hidden" name="opc" value="stock">
							<select name="proveedor" id="proveedor" class="form-control chzn-select" onchange="this.form.submit()">
							<option value="*">Todos</option>';
										$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
										while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
											if(@$_GET['proveedor']==$mostrarProveedor['id']) {
												$contenido.='
										<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
											}
											else {
												$contenido.='
										<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
											}	
										}
										if(isset($_GET['proveedor'])) { 
											$proveedor=$proveedor=$_GET['proveedor']; 
											$imprimir='onclick="imprimirArticulos(\'2\','.$proveedor.')"';
										}
										else { $imprimir=''; }	
							   $contenido.='
							</select>
						</form>
					</th>
				</tr>
				<tr>
					<th colspan="2">Acciones: </th>
					<th><a title="Imprimir Lista" '.$imprimir.'><i class="fa fa-print"></i></a></th>
				</tr>
				<tr>
					<th>Producto</th>
					<th>Stock</th>
					<th>Minimo</th>
				</tr>';
				while($resultadoBajoStock=mysqli_fetch_assoc($consultaBajoStock)) {
					$contenido.='
				<tr>
					<td>'.$resultadoBajoStock['nombre'].'</td>
					<td>'.$resultadoBajoStock['existencia'].'</td>
					<td>'.$resultadoBajoStock['existenciaMinima'].'</td>
				</tr>';
				}
		$contenido.='
			</table>
		</div>
		
		
		';
	}
	elseif (@$_GET['opc']=='grupos') {
		if(isset($_POST['id'])){
			if(@$_POST['crear']=='crear'){
				if(!empty($_POST['nombre']) && !empty($_POST['margen'])) {
					$nombre=ucwords($_POST['nombre']);
					$margen=number_format($_POST['margen'],2);
					if($crearGrupo=mysqli_query($conexion,"INSERT INTO grupos (nombre,margen) VALUES ('$nombre','$margen')")) {
						$id=mysqli_insert_id($conexion);
						$mensaje='
						<div class="alert alert-success">
							El Grupo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido creado correctamente.
						</div>';
					}
					else {
						$mensaje='
						<div class="alert alert-danger">
							Ocurrió un error al crear el Grupo.
						</div>';
					}
				}
			}
			elseif(@$_POST['accion']=='Editar Grupo') {
				$id=$_POST['id'];
				$nombre=ucwords($_POST['nombre']);
				$margen=number_format($_POST['margen'],2);
				if($editarGrupo=mysqli_query($conexion,"UPDATE grupos SET nombre='$nombre', margen='$margen' WHERE id='$id'")) {
					$mensaje='
					<div class="alert alert-success">
						El Grupo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido editado correctamente.
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al editar el Grupo ID: '.str_pad($mostrarGrupo['id'],4,"0",STR_PAD_LEFT).' ('.$mostrarGrupo['nombre'].').
					</div>';
				}
			}
		}
		if(isset($_GET['id'])){
			$id=$_GET['id'];
			$buscarGrupo=mysqli_query($conexion,"SELECT * FROM grupos WHERE id='$id' ORDER BY nombre");
			if(mysqli_num_rows($buscarGrupo)==1) {
				if(@$_POST['accion']=='Editar Grupo') {
					$id=$_POST['id'];
					$nombre=$_POST['nombre'];
					$margen=$_POST['margen'];
					if($editarGrupo=mysqli_query($conexion,"UPDATE grupos SET nombre='$nombre', margen='$margen' WHERE id='$id'")) {
						$mensaje='
						<div class="alert alert-success">
							El Grupo ID: '.str_pad($mostrarGrupo['id'],4,"0",STR_PAD_LEFT).' ('.$mostrarGrupo['nombre'].') ha sido editado correctamente.
						</div>';
					}
					else {
						$mensaje='
						<div class="alert alert-danger">
							Ocurrió un error al editar el Grupo ID: '.str_pad($mostrarGrupo['id'],4,"0",STR_PAD_LEFT).' ('.$mostrarGrupo['nombre'].').
						</div>';
					}
				}
				$mostrarGrupo=mysqli_fetch_assoc($buscarGrupo);
				$boton='
					<label class="control-label col-lg-4"></label>
					<div class="col-lg-4">
						<input name="deshacer" id="deshacer" type="reset" class="form-control btn btn-default" value="Deshacer">
					</div>
					<div class="col-lg-4">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Editar Grupo">
					</div>';
				$editar=TRUE;
				$mensaje='
					<div class="alert alert-warning">
						Estás a punto de editar el Grupo '.$mostrarGrupo['nombre'].' ('.str_pad($mostrarGrupo['id'],4,"0",STR_PAD_LEFT).').
					</div>';
				$atras='<input type="submit" class=""';
			}
			else { $editar=FALSE; }
		}
		if (@$editar==FALSE) { 
			$boton='
					<label class="control-label col-lg-7"></label>
					<div class="col-lg-5">
						<input name="crear" id="crear" type="hidden" class="form-control" value="crear">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Crear Grupo">
					</div>';
		}
		$contenido.='
		<div class="col-lg-4">
			'.$mensaje.'
			<div id="div-1" class="body">
				<form class="form-horizontal" name="grupos" id="grupos" method="post" action="index.php?menu=articulos&opc=grupos" autocomplete="off">
					<div class="form-group">
						<label for="id" class="control-label col-lg-4">ID</label>
						<div class="col-lg-8">
							<input type="text" id="id" name="id" value="'.@$mostrarGrupo['id'].'" readonly class="form-control">
						</div>
					</div>
					<div class="form-group">
						<label for="nombre" class="control-label col-lg-4">Nombre</label>
						<div class="col-lg-8">
							<input class="form-control" type="text" value="'.@$mostrarGrupo['nombre'].'" id="nombre" name="nombre" autofocus>
						</div>
					</div>
					<div class="form-group">
						<label for="margen" class="control-label col-lg-4">Margen %</label>
						<div class="col-lg-8">
							<input type="text" name="margen" value="'.@$mostrarGrupo['margen'].'" id="margen" class="form-control">
						</div>
					</div>
					<div class="form-group">
						'.$boton.'
					</div>
				</form>
			</div>
			<table class="table table-striped responsive-table table-hover table-bordered">
				<thead>
					<tr>
						<th>ID</th>
						<th>Nombre</th>
						<th>Margen %</th>
						<th style="text-align:center;"><i class="fa fa-search-dollar"></i></th>
						<th style="text-align:center;"><i class="fa fa-times"></i></th>
						<th style="text-align:center;"><i class="fa fa-trash"></i></th>
					</tr>
				</thead>
				<tbody>';
		$buscarGrupos=mysqli_query($conexion,"SELECT * FROM grupos ORDER BY nombre");
		while($mostrarGrupos=mysqli_fetch_assoc($buscarGrupos)) {
			$contenido.= '
					<tr>
						<td><a href="index.php?menu=articulos&opc=grupos&id='.$mostrarGrupos['id'].'">'.str_pad($mostrarGrupos['id'],4,"0",STR_PAD_LEFT).'</a></td>
						<td>'.$mostrarGrupos['nombre'].'</td>
						<td>'.$mostrarGrupos['margen'].'</td>';
						if($mostrarGrupos['ofertaCantidad']==1 || $mostrarGrupos['ofertaDirecta']==1) {
							$contenido.='
						<td style="text-align:center;"><a style="color:orange;" href="index.php?menu=articulos&opc=grupos&grupo='.$mostrarGrupos['id'].'"><i class="fa fa-search-dollar"></i></a></td>
						<td style="text-align:center;"><a style="color:purple;" href="index.php?menu=articulos&opc=grupos&eliminarOfertaGrupo='.$mostrarGrupos['id'].'"><i class="fa fa-times"></i></a></td>';
						}
						else {
							$contenido.='
						<td style="text-align:center;"><i class="fa fa-search-dollar"></i></td>
						<td style="text-align:center;"><i class="fa fa-times"></i></td>';
						}
						$contenido.='
						<td style="text-align:center;"><a style="color:red;" href="index.php?menu=articulos&opc=grupos&eliminarGrupo='.$mostrarGrupos['id'].'"><i class="fa fa-trash"></i></a></td>
					</tr>
				';
		}
		$contenido.='
				</tbody>
			</table>
		</div>
		<div class="col-lg-8">';
		
		if(isset($_GET['eliminarOfertaGrupo'])) {
			$id=$_GET['eliminarOfertaGrupo'];
			$consulta="UPDATE grupos SET ofertaCantidad='0', ofertaDirecta='0', dias='0', horas='0', cantidad='0', precio='0', descuento='0', descripcion='0', dDesde='0', dHasta='0', hDesde='0', hHasta='0' WHERE id='$id'";
			if(mysqli_query($conexion,$consulta)) {
				$contenido.='
						<div class="col-lg-12"><div class="alert alert-success">Todos los datos de oferta del grupo ID: '.$id.' han sido reseteados.</div></div>';
			}
			else {
				$contenido.='
						<div class="col-lg-12"><div class="alert alert-danger">Ocurrio un error al procesar la consulta</div></div>';
			}
		}
		if(isset($_GET['eliminarGrupo'])) {
			$id=$_GET['eliminarGrupo'];
			$nombres=mysqli_fetch_assoc(mysqli_query($conexion,"SELECT nombre FROM grupos WHERE id='$id'"));
			$nombre=$nombres['nombre'];
			$consulta="DELETE FROM grupos WHERE id='$id'";
			$consulta2="UPDATE articulos SET grupo='0' WHERE grupo='$id'";
			if(mysqli_query($conexion,$consulta)) {
				mysqli_query($conexion,$consulta2);
				$contenido.='
						<div class="col-lg-12"><div class="alert alert-success">El Grupo ID: '.$id.' fue eliminado correctamente.</div></div>';
			}
			else {
				$contenido.='
						<div class="col-lg-12"><div class="alert alert-danger">Ocurrio un error al procesar la consulta</div></div>';
			}
		}
		if(isset($_POST['idGrupo'])) {
			$idGrupo=$_POST['idGrupo'];
			$buscar=mysqli_query($conexion,"SELECT * FROM grupos WHERE id='$idGrupo'");
			$descripcion=$_POST['descripcion'];
			if(mysqli_num_rows($buscar)!=1) {
				$error=TRUE;
				$mensaje='El Grupo seleccionado no existe en la Base de Datos: '.$idGrupo;
			}
			else {
				if(@$_POST['tipoOferta']==1) {
					$ofertaCantidad='1';
					$cantidad=$_POST['cantidad'];
					$precio=$_POST['precio'];
					$ofertaDirecta='0';
					$descuento='0';
				}
				elseif(@$_POST['tipoOferta']==2) { 
					$ofertaCantidad='0';
					$cantidad='0';
					$precio='0';
					$ofertaDirecta='1';
					$descuento=$_POST['descuento'];
				}
				else {
					$error=TRUE;
					$mensaje='Debe elegirse algun tipo de Oferta';
				}
				if(isset($_POST['dias'])) {
					$dias='1';
					$dDesde=$_POST['dDesde'];
					$dHasta=$_POST['dHasta'];
				}
				else {
					$dias='0';
					$dDesde='0';
					$dHasta='0';
				}
				if(isset($_POST['horas'])) {
					$horas='1';
					$hDesde=$_POST['hDesde'];
					$hHasta=$_POST['hHasta'];
				}
				else {
					$horas='0';
					$hDesde='0';
					$hHasta='0';
				}
				
				if(@$error==TRUE) {
					$contenido.='
						<div class="col-lg-12"><div class="alert alert-danger">'.$mensaje.'</div></div>';
				}
				else {
					$consulta="UPDATE grupos SET descripcion='$descripcion', ofertaCantidad='$ofertaCantidad', cantidad='$cantidad', precio='$precio', ofertaDirecta='$ofertaDirecta', descuento='$descuento', dias='$dias', horas='$horas', dDesde='$dDesde', dHasta='$dHasta', hDesde='$hDesde', hHasta='$hHasta' WHERE id='$idGrupo'";
					if(mysqli_query($conexion,$consulta)) {
						$mensaje='La oferta de Grupo ha sido cargada exitosamente. ID: '.$idGrupo;
						$contenido.='
							<div class="col-lg-12"><div class="alert alert-success">'.$mensaje.'</div></div>';
					}
					else {
						$mensaje='Ocurrio un error al cargar la oferta de Grupo. ID: '.$idGrupo;
						$contenido.='
							<div class="col-lg-12"><div class="alert alert-success">'.$mensaje.'</div></div>';
					}
				}
			}
		}
		$contenido.='
			<form method="get" name="grupo">
				<div class="col-lg-12"><h3 style="margin-left:25px;">Nueva Oferta</h3></div>
				<input type="hidden" name="menu" value="articulos">
				<input type="hidden" name="opc" value="grupos">
				<div class="col-lg-4">
					<select name="grupo" class="form-control" onchange="this.form.submit()">
						<option>Seleccionar Grupo...</option>';
						$bGrupos=mysqli_query($conexion,"SELECT * FROM grupos ORDER BY nombre");
						while($mGrupos=mysqli_fetch_assoc($bGrupos)) {
							if(@$_GET['grupo']==$mGrupos['id']) {
								$contenido.='<option value="'.$mGrupos['id'].'" selected>'.$mGrupos['nombre'].'</option>';
							}
							else {
								$contenido.='<option value="'.$mGrupos['id'].'">'.$mGrupos['nombre'].'</option>';
							}
						}	
						if(isset($_GET['grupo'])) {
							$idG=$_GET['grupo'];
							$bDatos=mysqli_query($conexion,"SELECT * FROM grupos WHERE id='$idG'");
							if(mysqli_num_rows($bDatos)==1) {
								$ofertaGrupo=mysqli_fetch_assoc($bDatos);
							}
						}
					$contenido.='
					</select>
				</div>
			</form>
			<form method="post" name="nuevaOferta" action="index.php?menu=articulos&opc=grupos">
				<input type="hidden" name="idGrupo" value="'.@$_GET['grupo'].'">
				<div class="col-lg-8"><input type="text" class="form-control" name="descripcion" value="'.@$ofertaGrupo['descripcion'].'" placeholder="Descripcion de la Oferta"></div>
				
				<div class="col-lg-12"></div>';
				
				if(@$ofertaGrupo['ofertaCantidad']==1) {
					$contenido.='
				<div class="col-lg-1"><input type="radio" class="form-control" name="tipoOferta" value="1" onclick="ofertaGrupo(1)" checked></div>
				<div class="col-lg-4"><label style="line-height:38px;">Oferta Cantidad:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="text" class="form-control" id="cantidad" name="cantidad" value="'.@$ofertaGrupo['cantidad'].'" placeholder="cantidad">
						<span class="input-group-addon"><span style="font-weight:bold;">U</span></span>
					</div>
				</div>
				<div class="col-lg-1"><label style="line-height:38px;">x</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="text" class="form-control" id="precio" name="precio" value="'.@$ofertaGrupo['precio'].'" placeholder="precio">
						<span class="input-group-addon"><span style="font-weight:bold;">$</span></span>
					</div>
				</div>
				
				<div class="col-lg-12"></div>';
					
				}
				else {
					$contenido.='
				<div class="col-lg-1"><input type="radio" class="form-control" name="tipoOferta" value="1" onclick="ofertaGrupo(1)"></div>
				<div class="col-lg-4"><label style="line-height:38px;">Oferta Cantidad:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="text" class="form-control" id="cantidad" name="cantidad" value="'.@$ofertaGrupo['cantidad'].'" placeholder="cantidad" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;">U</span></span>
					</div>
				</div>
				<div class="col-lg-1"><label style="line-height:38px;">x</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="text" class="form-control" id="precio" name="precio" value="'.@$ofertaGrupo['precio'].'" placeholder="precio" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;">$</span></span>
					</div>
				</div>
				
				<div class="col-lg-12"></div>';
				}
				if(@$ofertaGrupo['ofertaDirecta']==1) {
					$contenido.='
				<div class="col-lg-1"><input type="radio" class="form-control" name="tipoOferta" value="2" onclick="ofertaGrupo(2)" checked></div>
				<div class="col-lg-4"><label style="line-height:38px;">Oferta Directa:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="text" class="form-control" id="descuento" name="descuento" value="'.@$ofertaGrupo['descuento'].'" placeholder="descuento">
						<span class="input-group-addon"><span style="font-weight:bold;">%</span></span>
					</div>
				</div>

				<div class="col-lg-12"></div>';
				}
				else {
					$contenido.='
				<div class="col-lg-1"><input type="radio" class="form-control" name="tipoOferta" value="2" onclick="ofertaGrupo(2)"></div>
				<div class="col-lg-4"><label style="line-height:38px;">Oferta Directa:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="text" class="form-control" id="descuento" name="descuento" value="'.@$ofertaGrupo['descuento'].'" placeholder="descuento" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;">%</span></span>
					</div>
				</div>

				<div class="col-lg-12"></div>';
				}
				if(@$ofertaGrupo['dias']==1) {
					$contenido.='
				<div class="col-lg-1"><input type="checkbox" class="form-control" id="dias" name="dias" onclick="ofertaGrupo(3)" checked></div>
				<div class="col-lg-4"><label style="line-height:38px;">Restriccion Dias:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="date" class="form-control" id="dDesde" name="dDesde" value="'.@$ofertaGrupo['dDesde'].'">
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-calendar"></i></span></span>
					</div>
				</div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="date" class="form-control" id="dHasta" name="dHasta" value="'.@$ofertaGrupo['dHasta'].'">
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-calendar"></i></span></span>
					</div>
				</div>
				
				<div class="col-lg-12"></div>';
				}
				else {
					$contenido.='
				<div class="col-lg-1"><input type="checkbox" class="form-control" id="dias" name="dias" onclick="ofertaGrupo(3)"></div>
				<div class="col-lg-4"><label style="line-height:38px;">Restriccion Dias:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="date" class="form-control" id="dDesde" name="dDesde" value="'.@$ofertaGrupo['dDesde'].'" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-calendar"></i></span></span>
					</div>
				</div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="date" class="form-control" id="dHasta" name="dHasta" value="'.@$ofertaGrupo['dHasta'].'" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-calendar"></i></span></span>
					</div>
				</div>
				
				<div class="col-lg-12"></div>';
				}
				if(@$ofertaGrupo['horas']==1) {
					$contenido.='
				<div class="col-lg-1"><input type="checkbox" class="form-control" id="horas" name="horas" onclick="ofertaGrupo(4)" checked></div>
				<div class="col-lg-4"><label style="line-height:38px;">Restriccion Horas:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="time" class="form-control" id="hDesde" name="hDesde" value="'.@$ofertaGrupo['hDesde'].'" >
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-clock"></i></span></span>
					</div>
				</div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="time" class="form-control" id="hHasta" name="hHasta" value="'.@$ofertaGrupo['hHasta'].'" >
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-clock"></i></span></span>
					</div>
				</div>
				
				<div class="col-lg-12"></div>';
				}
				else {
					$contenido.='
				<div class="col-lg-1"><input type="checkbox" class="form-control" id="horas" name="horas" onclick="ofertaGrupo(4)"></div>
				<div class="col-lg-4"><label style="line-height:38px;">Restriccion Horas:</label></div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="time" class="form-control" id="hDesde" name="hDesde" value="'.@$ofertaGrupo['hDesde'].'" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-clock"></i></span></span>
					</div>
				</div>
				<div class="col-lg-3">
					<div class="input-group">
						<input type="time" class="form-control" id="hHasta" name="hHasta" value="'.@$ofertaGrupo['hHasta'].'" disabled>
						<span class="input-group-addon"><span style="font-weight:bold;"><i class="fa fa-clock"></i></span></span>
					</div>
				</div>
				
				<div class="col-lg-12"></div>';
				}
				$contenido.='
				<div class="col-lg-4"></div>
				<div class="col-lg-4"><input type="submit" class="form-control btn-success" style="font-weight:bold;" value="Cargar Oferta"></div>
				<div class="col-lg-4"></div>
			</form>
		</div>
		';		
		echo '

		';
	}
	elseif (@$_GET['opc']=='marcas') {
		if(isset($_POST['id'])){
			if(@$_POST['crear']=='crear'){
				$nombre=ucwords($_POST['nombre']);
				$proveedor=$_POST['proveedor'];
				$grupo=$_POST['grupo'];
				if($crearMarca=mysqli_query($conexion,"INSERT INTO marcas (nombre,proveedor,grupo) VALUES ('$nombre','$proveedor','$grupo')")) {
					$id=mysqli_insert_id($conexion);
					$mensaje='
					<div class="alert alert-success">
						La Marca '.$nombre.' (ID: '.str_pad($id,4,"0",STR_PAD_LEFT).') ha sido creado correctamente.
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al crear la Marca.
					</div>';
				}
			}
			elseif(@$_POST['accion']=='Editar Marca') {
				$id=$_POST['id'];
				$nombre=ucwords($_POST['nombre']);
				@$proveedor=$_POST['proveedor'];
				@$grupo=$_POST['grupo'];
				if($editarMarca=mysqli_query($conexion,"UPDATE marcas SET nombre='$nombre', proveedor='$proveedor', grupo='$grupo' WHERE id='$id'")) {
					$mensaje='
					<div class="alert alert-success">
						La Marca ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido editado correctamente.
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al editar la Marca ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.').
					</div>';
				}
			}
		}
		if(isset($_GET['id'])){
			$id=$_GET['id'];
			$buscarMarca=mysqli_query($conexion,"SELECT * FROM marcas WHERE id='$id'");
			if(mysqli_num_rows($buscarMarca)==1) {
				if(@$_POST['accion']=='Editar Marca') {
					$id=$_POST['id'];
					$nombre=$_POST['nombre'];
					$proveedor=$_POST['proveedor'];
					$grupo=$_POST['grupo'];
					if($editarMarca=mysqli_query($conexion,"UPDATE marcas SET nombre='$nombre', proveedor='$proveedor', grupo='$grupos' WHERE id='$id'")) {
						$mensaje='
						<div class="alert alert-success">
							La Marca ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido editada correctamente.
						</div>';
					}
					else {
						$mensaje='
						<div class="alert alert-danger">
							Ocurrió un error al editar la Marca ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.').
						</div>';
					}
				}
				$mostrarMarca=mysqli_fetch_assoc($buscarMarca);
				$boton='
					<label class="control-label col-lg-4"></label>
					<div class="col-lg-4">
						<input name="deshacer" id="deshacer" type="reset" class="form-control btn btn-default" value="Deshacer">
					</div>
					<div class="col-lg-4">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Editar Marca">
					</div>';
				$editar=TRUE;
				$mensaje='
					<div class="alert alert-warning">
						Estás a punto de editar la Marca '.$mostrarMarca['nombre'].' ('.str_pad($mostrarMarca['id'],4,"0",STR_PAD_LEFT).').
					</div>';
				$atras='<input type="submit" class=""';
			}
			else { $editar=FALSE; }
		}
		if (@$editar==FALSE) { 
			$boton='
					<label class="control-label col-lg-8"></label>
					<div class="col-lg-4">
						<input name="crear" id="crear" type="hidden" class="form-control" value="crear">
						<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Crear Marca">
					</div>';
		}
		$contenido.='
		<div class="col-lg-6">
			'.$mensaje.'
			<div id="div-1" class="body">
				<form class="form-horizontal" name="grupos" id="grupos" method="post" action="index.php?menu=articulos&opc=marcas" autocomplete="off">
					<div class="form-group">
						<label for="id" class="control-label col-lg-4">ID</label>
						<div class="col-lg-8">
							<input type="text" id="id" name="id" value="'.@$mostrarMarca['id'].'" readonly class="form-control">
						</div>
					</div>
					<div class="form-group">
						<label for="nombre" class="control-label col-lg-4">Nombre</label>
						<div class="col-lg-8">
							<input class="form-control" type="text" value="'.@$mostrarMarca['nombre'].'" id="nombre" name="nombre" autofocus>
						</div>
					</div>
					<div class="form-group">
						<label class="control-label col-lg-4">Proveedor</label>
						<div class="col-lg-8">
							<select name="proveedor" id="proveedor" class="form-control chzn-select">';
								$obtenerProveedor=mysqli_query($conexion,"SELECT id,nombre FROM proveedores ORDER BY nombre");
								while($mostrarProveedor=mysqli_fetch_assoc($obtenerProveedor)) {
									if(@$mostrarMarca['proveedor']==$mostrarProveedor['id']) {
										$contenido.='
								<option selected value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
									}
									else {
										$contenido.='
								<option value="'.$mostrarProveedor['id'].'">'.$mostrarProveedor['nombre'].'</option>';
									}	
								}
					   $contenido.='
							</select>
					   </div>
					</div>
					<div class="form-group">
						<label class="control-label col-lg-4">Grupo</label>
						<div class="col-lg-8">
							<select name="grupo" id="grupo" class="form-control chzn-select">';
								$obtenerGrupo=mysqli_query($conexion,"SELECT id,nombre FROM grupos ORDER BY nombre");
								while($mostrarGrupo=mysqli_fetch_assoc($obtenerGrupo)) {
									if(@$mostrarMarca['grupo']==$mostrarGrupo['id']) {
										$contenido.='
								<option selected value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
									}
									else {
										$contenido.='
								<option value="'.$mostrarGrupo['id'].'">'.$mostrarGrupo['nombre'].'</option>';
									}	
								}
					   $contenido.='
							</select>
					   </div>
					</div>
					<div class="form-group">
						'.$boton.'
					</div>
				</form>
			</div>
		</div>
		<div class="col-lg-6">
			<table class="table table-striped responsive-table table-hover table-bordered">
				<thead>
					<tr>
						<th>ID</th>
						<th>Nombre</th>
						<th>Proveedor</th>
						<th>Grupo</th>
					</tr>
				</thead>
				<tbody>';
		$buscarMarcas=mysqli_query($conexion,"SELECT * FROM marcas ORDER BY id DESC");
		while($mostrarMarcas=mysqli_fetch_assoc($buscarMarcas)) {
			$prov=$mostrarMarcas['proveedor'];
			$b_prov=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM proveedores WHERE id='$prov'"));
			$grup=$mostrarMarcas['grupo'];
			$b_grup=mysqli_fetch_array(mysqli_query($conexion,"SELECT nombre FROM grupos WHERE id='$grup'"));
			$contenido.= '
					<tr>
						<td><a href="index.php?menu=articulos&opc=marcas&id='.$mostrarMarcas['id'].'">'.str_pad($mostrarMarcas['id'],4,"0",STR_PAD_LEFT).'</a></td>
						<td>'.$mostrarMarcas['nombre'].'</td>
						<td>'.$b_prov[0].'</td>
						<td>'.$b_grup[0].'</td>
					</tr>
				';
		}
		$contenido.='
				</tbody>
			</table>
		</div>
		';		
	}
	elseif (@$_GET['opc']=='restaurar') {
		$id=@$_GET['id'];
		if($id!=0 && $id!='') {
			$restaurar=mysqli_query($conexion,"UPDATE articulos SET activo=1 WHERE ID='$id'");

			echo '	<script>
						history.back();
					</script>';
		}
	}
	elseif (@$_GET['opc']=='eliminar') {
		$id=@$_GET['id'];
		if($id!=0 && $id!='') {
			$eliminar=mysqli_query($conexion,"UPDATE articulos SET activo=0 WHERE ID='$id'");
		
			echo '	<script>
						history.back();
					</script>';
		}
	}
	elseif (@$_GET['opc']=='editarMasivo') {
		if(isset($_POST['id'])){
			//Editar Articulo
			if(@$_POST['accion']=='Editar Articulo') {
				//Datos del articulo
				$id=$_POST['id'];
				if(empty($_POST['lista'])) { $_POST['lista']='0.00'; }
				$lista=number_format($_POST['lista'],2,".","");
				if(empty($_POST['dtoGral'])) { $_POST['dtoGral']='0.00'; }
				$dtoGral=number_format($_POST['dtoGral'],2,".","");
				if(empty($_POST['costo'])) { $_POST['costo']='0.00'; }
				$costo=number_format($_POST['costo'],2,".","");
				if(empty($_POST['costoOferta'])) { $_POST['costoOferta']='0.00'; }
				$costoOferta=number_format($_POST['costoOferta'],2,".","");
				if(empty($_POST['precio'])) { $_POST['precio']='0.00'; }
				$precio=number_format($_POST['precio'],2,".","");
				if(empty($_POST['precioOferta'])) { $_POST['precioOferta']='0.00'; }
				$precioOferta=number_format($_POST['precioOferta'],2,".","");
				if(empty($_POST['precioCant'])) { $_POST['precioCant']='0.00'; }
				$precioCant=number_format($_POST['precioCant'],2,".","");
				if(empty($_POST['precioEmp'])) { $_POST['precioEmp']='0.00'; }
				$precioEmp=number_format($_POST['precioEmp'],2,".","");
				$nombre=$_POST['nombre'];
				//Opciones de Oferta
				$ofertaDia=$_POST['ofertaDia'];
				
				if(empty($_POST['ofertaDiaDesdeHasta'])) { $ofertaDiaDesde='0000-00-00'; $ofertaDiaHasta='0000-00-00'; }
				else {
					$obtenerOfertaDia=explode(" - ",$_POST['ofertaDiaDesdeHasta']);
					$convertDiaDesde=explode("/",$obtenerOfertaDia[0]);
					$ofertaDiaDesde=$convertDiaDesde[2].'-'.$convertDiaDesde[1].'-'.$convertDiaDesde[0];
					$convertDiaHasta=explode("/",$obtenerOfertaDia[1]);
					$ofertaDiaHasta=$convertDiaHasta[2].'-'.$convertDiaHasta[1].'-'.$convertDiaHasta[0];
				}
				$ofertaHora=$_POST['ofertaHora'];
				if(empty($_POST['ofertaHoraDesdeHasta'])) { $ofertaHoraDesde='00:00:00'; $ofertaHoraHasta='00:00:00'; }
				else {
					$obtenerOfertaHora=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[0]=substr($obtenerOfertaHora[0],0,5);
					$convertHoraDesde=explode(":",$obtenerOfertaHora[0]);
					$ofertaHoraDesde=$convertHoraDesde[0].':'.$convertHoraDesde[1].':00';
					$obtenerOfertaHasta=explode(" - ",$_POST['ofertaHoraDesdeHasta']);
					$obtenerOfertaHora[1]=substr($obtenerOfertaHora[1],0,5);
					$convertHoraHasta=explode(":",$obtenerOfertaHora[1]);
					$ofertaHoraHasta=$convertHoraHasta[0].':'.$convertHoraHasta[1].':00';
				}
				$ofertaCant=$_POST['ofertaCant'];
				$ofertaCantN=$_POST['ofertaCantN'];
				$consultaArticulo="UPDATE articulos SET lista='$lista', dtoGral='$dtoGral', costo='$costo', costoOferta='$costoOferta', precio='$precio', precioOferta='$precioOferta', precioCant='$precioCant', precioEmp='$precioEmp', ofertaDia='$ofertaDia', ofertaDiaDesde='$ofertaDiaDesde', ofertaDiaHasta='$ofertaDiaHasta', ofertaHora='$ofertaHora', ofertaHoraDesde='$ofertaHoraDesde', ofertaHoraHasta='$ofertaHoraHasta',	ofertaCant='$ofertaCant', ofertaCantN='$ofertaCantN' WHERE id='$id'";
				if($editarArticulo=mysqli_query($conexion,$consultaArticulo)) {
				/* if($editarArticulo=mysqli_query($conexion,"UPDATE articulos SET nombre='$nombre', proveedor='$proveedor', grupo='$grupo' WHERE id='$id'")) { */
					$mensaje='
					<div class="alert alert-success">
						El Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.') ha sido editado correctamente. <a href="javascript:window.history.go(-2)">Volver.</a>
					</div>';
				}
				else {
					$mensaje='
					<div class="alert alert-danger">
						Ocurrió un error al editar el Articulo ID: '.str_pad($id,4,"0",STR_PAD_LEFT).' ('.$nombre.'). <a href="javascript:window.history.go(-2)">Volver.</a><br>
						'.$consultaArticulo.'
					</div>';
				}
			}
		}
		elseif(isset($_GET['id'])){
			$editando='';
			$mensaje='';
			$articulos=$_GET['id'];
			for ($i=0;$i<count($articulos);$i++) {     
				$articuloId=$articulos[$i];
				$buscarArticulo=mysqli_query($conexion,"SELECT * FROM articulos WHERE ID='$articuloId'");
				if(mysqli_num_rows($buscarArticulo)==1) {
					$mostrarArticulo=mysqli_fetch_assoc($buscarArticulo);
											
					if(@$mostrarArticulo['OfertaDia']==1) { 
						$diaDesde=explode("-",$mostrarArticulo['OfertaDiaDesde']); // aaaa-mm-dd
						$diaDesde=$diaDesde[2].'/'.$diaDesde[1].'/'.$diaDesde[0]; // dd/mm/aaaa
						$diaHasta=explode("-",$mostrarArticulo['OfertaDiaHasta']); // aaaa-mm-dd
						$diaHasta=$diaHasta[2].'/'.$diaHasta[1].'/'.$diaHasta[0]; // dd/mm/aaaa
						$dia=$diaDesde.' - '.$diaHasta;
					}
					else { $dia='-'; }
					if(@$mostrarArticulo['OfertaHora']==1) { 
						$horaDesde=explode(":",$mostrarArticulo['OfertaHoraDesde']); // hh:mm:ss
						$horaDesde=$horaDesde[0].':'.$horaDesde[1].' hs'; //  hh:mm:ss
						$horaHasta=explode(":",$mostrarArticulo['OfertaHoraHasta']); // hh:mm:ss
						$horaHasta=$horaHasta[0].':'.$horaHasta[1].' hs'; // hh:mm:ss
						$hora=$horaDesde.' - '.$horaHasta;
					}
					else { $hora='-'; }
					if(@$mostrarArticulo['OfertaCant']==1) { 
						$cantidad=$mostrarArticulo['OfertaCantN'];
						$cantidad.=' x $ ';
						$cantidad.=number_format(($mostrarArticulo['OfertaCantN']*$mostrarArticulo['precioCant']),2,".","");
					}
					else { $cantidad='-'; }

					$editando.='
					<tr>
						<td>'.$mostrarArticulo['ID'].'</td>
						<td>'.$mostrarArticulo['nombre'].'</td>
						<td>'.$mostrarArticulo['lista'].'</td>
						<td>'.$mostrarArticulo['dtoGral'].'</td>
						<td>'.$mostrarArticulo['costo'].'</td>
						<td>'.$mostrarArticulo['costoOferta'].'</td>
						<td>'.$mostrarArticulo['precio'].'</td>
						<td>'.$mostrarArticulo['precioOferta'].'</td>
						<td>'.$mostrarArticulo['precioCant'].'</td>
						<td>'.$mostrarArticulo['precioEmp'].'</td>
						<td>'.$dia.'</td>
						<td>'.$hora.'</td>
						<td>'.$cantidad.'</td>
					</tr>';
				}
			}
			$contenido.='
			<div class="col-lg-12">'.$mensaje.'</div>
			<div class="col-lg-12">
				<table id="dataTable" class="table table-bordered table-condensed table-hover table-striped">
					<tr>
						<th>ID</th>
						<th>Nombre</th>
						<th>P. Lista</th>
						<th>Desc</th>
						<th>P. Final</th>
						<th>P. Oferta</th>
						<th>Venta</th>
						<th>V. Oferta</th>
						<th>V. Cant</th>
						<th>V. Empl</th>
						<th>Of. Dias</th>
						<th>Of. Horas</th>
						<th>Of. Cant</th>
					</tr>
					'.$editando.'
				</table>
			</div>
				<form class="form-horizontal" name="articulos" id="articulos" method="post" action="index.php?menu=articulos&opc=editarMasivo" autocomplete="off">
					<div class="col-lg-6">	
						<div class="form-group">
							<label for="lista" class="control-label col-lg-4">Precio Costo (Lista)</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="lista" name="lista" class="form-control" type="text" value="" tabindex="1" autofocus>
									<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label for="dtoGral" class="control-label col-lg-4">Descuento</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="dtoGral" name="dtoGral" class="form-control" type="text" value="" tabindex="2">
									<span class="input-group-addon"><span style="font-weight:bold;">%</span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label for="costo" class="control-label col-lg-4">Precio Costo (Nominal)</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="costo" name="costo" class="form-control" type="text" value="" tabindex="3">
									<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label for="costoOferta" class="control-label col-lg-4">Precio Costo (Oferta)</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="costoOferta" name="costoOferta" class="form-control" type="text" value="" tabindex="4">
									<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
								</div>
							</div>
						</div>
						<hr>
						<div class="form-group">
							<label for="precio" class="control-label col-lg-4">Precio Venta (Lista)</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="precio" name="precio" class="form-control" type="text" value="" tabindex="5">
									<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label for="precioOferta" class="control-label col-lg-4">Precio Venta (Oferta)</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="precioOferta" name="precioOferta" class="form-control" type="text" value="" tabindex="6">
									<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label for="precioCant" class="control-label col-lg-4">Precio Venta (Cant)</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="precioCant" name="precioCant" class="form-control" type="text" value="" tabindex="7">
									<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label for="precioEmp" class="control-label col-lg-4">Precio Venta (Empl)</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input id="precioEmp" name="precioEmp" class="form-control" type="text" value="" tabindex="8">
									<span class="input-group-addon"><span class="glyphicon glyphicon-usd"></span></span>
								</div>
							</div>
						</div>
					</div>
					<div class="col-lg-6">
						<div class="form-group">
							<label class="control-label col-lg-4">Oferta por Dias</label>
								<div class="col-lg-8">
									<div class="checkbox">
										<div class="col-lg-4">
										
											<input type="radio" name="ofertaDia" value="1" tabindex="9"> Si
										</div>
										<div class="col-lg-4">
											<input type="radio" name="ofertaDia" value="0" tabindex="10"> No
										</div>
									</div>
								</div>
							<label>
						</div>
						<div class="form-group">
							<label class="control-label col-lg-4">Fecha Oferta</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input name="ofertaDiaDesdeHasta" id="ofertaDiaDesdeHasta" class="form-control" type="text" data-mask="99/99/9999 - 99/99/9999" tabindex="11">
									<span class="input-group-addon"><span class="glyphicon glyphicon-calendar"></span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label class="control-label col-lg-4">Oferta por Horas</label>
								<div class="col-lg-8">
									<div class="checkbox">
										<div class="col-lg-4">
											<input type="radio" name="ofertaHora" value="1"  tabindex="12"> Si
										</div>
										<div class="col-lg-4">
											<input type="radio" name="ofertaHora" value="0" tabindex="13"> No
										</div>
									</div>
								</div>
							<label>
						</div>
						<div class="form-group">
							<label class="control-label col-lg-4">Horario Oferta</label>
							<div class="col-lg-8">
								<div class="input-group">
									<input name="ofertaHoraDesdeHasta" id="ofertaHoraDesdeHasta" class="form-control" type="text" value="" data-mask="99:99 hs - 99:99 hs" tabindex="14">
									<span class="input-group-addon"><span class="glyphicon glyphicon-time"></span></span>
								</div>
							</div>
						</div>
						<div class="form-group">
							<label class="control-label col-lg-4">Oferta por Cantidad</label>
								<div class="col-lg-8">
									<div class="checkbox">
										<div class="col-lg-4">
											<input type="radio" name="ofertaCant" value="1" tabindex="15"> Si
										</div>
										<div class="col-lg-4">
											<input type="radio" name="ofertaCant" value="0" tabindex="16"> No
										</div>
									</div>
								</div>
							<label>
						</div>
						<div class="form-group">
							<label class="control-label col-lg-4">Cantidad</label>
							<div class="col-lg-8">
								<input name="ofertaCantN" id="ofertaCantN" class="form-control" value="" type="text"  tabindex="17">
							</div>
						</div>
						<div class="form-group">
							<div class="col-lg-4">
								<input name="accion" id="accion" type="submit" class="form-control btn btn-success" value="Editar Articulos">
							</div>
						</div>
					</div>
				</form>';	
		}
	}
	else { 
		$contenido.='
		<div class="col-lg-3">
			<div class="alert alert-success">
				<ul>
					<li>Desde este panel se podran acceder a todas las configuracion respectivas a los articulos en el sistema.</li>
					<li>Desde aca se pueden crear, editar y eliminar articulos.</li>
					<li>Asi como tambien actualizar sus precios en forma masiva, clasificarlos, armar combos y demas.</li>
				</ul>
			</div>
		</div>
		<div class="col-lg-9">
			<table class="table table-striped responsive-table table-hover table-bordered">
				<thead>
					<tr>
						<th colspan="3" style="text-align:center;">Referencias</th>
					</tr>
				</thead>
				<tbody>
					<tr>
						<td><i class="fa fa-home"></i></td>
						<td>Inicio</td>
						<td>Pagina principal de articulos.</td>
					</tr>
					<tr>
						<td><i class="fa fa-search"></i></td>
						<td>Ver Articulos</td>
						<td>Buscar, ver, filtrar y editar articulos.</td>
					</tr>
					<tr>
						<td><i class="fa fa-calendar-plus"></i></td>
						<td>Crear Articulo</td>
						<td>Crear nuevo articulo o editarlo si ya existe.</td>
					</tr>
					<tr>
						<td><i class="fa fa-registered"></i></td>
						<td>Crear Marcas</td>
						<td>Crear o editar marcas para los articulos.</td>
					</tr>
					<tr>
						<td><i class="fa fa-boxes"></i></td>
						<td>Crear Grupos</td>
						<td>Crear o editar grupos para los articulos.</td>
					</tr>
					<tr>
						<td><i class="far fa-clone"></i></td>
						<td>Crear Combos</td>
						<td>Crear o editar combos de articulos. Precios especiales para un conjunto de articulos.</td>
					</tr>
					<tr>
						<td><i class="fa fa-donate"></i></td>
						<td>Actualizar Precios</td>
						<td>Actualizacion masiva de precios, segun filtro especifico. Por marca, proveedor, etc.</td>
					</tr>
					<tr>
						<td><i class="fa fa-list-ol"></i></td>
						<td>Stock</td>
						<td>Ver y editar stock de articulos. Estadisticas al respecto.</td>
					</tr>
				</tbody>
			</table>
		</div>';
	}
		
?>
<div class="box">
	<header>
		<div class="icons iconsW">
			<a style="color:#333" title="Ver Articulos" class="btn-lg" href="index.php?menu=articulos">
				<i class="fa fa-home"></i>
				<span class="menuW">Inicio</span>
			</a>
		</div>
		<div class="icons iconsW" style="width:84px;">
			<a style="color:#333" title="Ver Articulos" class="btn-lg" href="index.php?menu=articulos&opc=ver-todos">
				<i class="fa fa-search"></i>
				<span class="menuW">Ver Artículos</span>
			</a>
		</div>
		<div class="icons iconsW">
			<a style="color:#333" title="Crear Nuevo" data-toggle="modal" data-placement="bottom" class="btn-lg" href="#insertarCodigo" onclick="modalFocus('articulos')">
				<i class="fa fa-calendar-plus"></i>
				<span class="menuW">Crear Artículo</span>
			</a>
		</div>
		<div class="icons iconsW">
			<a style="color:#333" title="Crear Marcas" class="btn-lg" href="index.php?menu=articulos&opc=marcas">
				<i class="fa fa-registered"></i>
				<span class="menuW">Marcas</span>
			</a>
		</div>
		<div class="icons iconsW">
			<a style="color:#333" title="Crear Grupos" class="btn-lg" href="index.php?menu=articulos&opc=grupos">
				<i class="fa fa-boxes"></i>
				<span class="menuW">Grupos</span>
			</a>
		</div>
		<div class="icons iconsW">
			<a style="color:#333" title="Crear Combos" class="btn-lg" href="index.php?menu=articulos&opc=combos">
				<i class="far fa-clone"></i>
				<span class="menuW">Combos</span>
			</a>
		</div>
		<div class="icons iconsW">
			<a style="color:#333" title="Stock" class="btn-lg" href="index.php?menu=articulos&opc=stock">
				<i class="fa fa-list-ol"></i>
				<span class="menuW">Stock</span>
			</a>
		</div>
	</header>
	<div class="body" style="min-height:400px;">

		<div class="row">
		
			<?php echo $contenido; ?>
		</div>
	</div>
</div>
<div id="insertarCodigo" class="modal fade">
	<form class="form-horizontal" name="codigo" id="codigo" method="get" action="" autocomplete="off">
		<div class="modal-dialog">
			<div class="modal-content">
				<div class="modal-header">
					<button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
					<h4 class="modal-title">Ingrese el código del artículo:</h4>
				</div>
				<div class="modal-body">
					<div class="col-lg-12">	
						<div class="col-lg-2"></div>
						<div class="col-lg-8">
							<input type="hidden" id="menu" name="menu" value="articulos" class="form-control">
							<input type="hidden" id="opc" name="opc" value="nuevo" class="form-control">
							<input type="text" id="id" name="id" value="" class="form-control">
							<br>
							<br>
						</div>
						<div class="col-lg-2"></div>
					</div>
				</div>
				<div class="modal-footer">
					<button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
					<input type="submit" class="btn btn-success" value="Ingresar">
				</div>
			</div>
			<!-- /.modal-content -->
		</div>
		<!-- /.modal-dialog -->
	</form>
</div>
<div id="buscarArticulo" class="modal fade">
	<form class="form-horizontal" name="codigo" id="codigo" method="get" action="" autocomplete="off">
		<div class="modal-dialog" style="width:800px;">
			<div class="modal-content">
				<div class="modal-header">
					<button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
					<h4 class="modal-title">Ingrese el nombre del artículo:</h4>
				</div>
				<div class="modal-body">
					<div class="col-lg-12">	
						<div class="col-lg-2"></div>
						<div class="col-lg-8">
							<input type="hidden" id="menu" name="menu" value="articulos" class="form-control">
							<input type="hidden" id="opc" name="opc" value="nuevo" class="form-control">
							<input type="text" id="buscarArticulos2" name="buscarArticulos2" value="" class="form-control" onKeyUp="mostrarArticulos2();">
							<br>
							<br>
						</div>
						<div class="col-lg-2"></div>
					</div>
					<div class="col-lg-12" id="mostrarArticulos2"></div>
				</div>
				<div class="modal-footer">
				</div>
			</div>
			<!-- /.modal-content -->
		</div>
		<!-- /.modal-dialog -->
	</form>
</div>