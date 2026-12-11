using DBCC.Datos;
using DBCC.Modelos;
using System.Globalization;
namespace DBCC;
public partial class ParticipacionPage : ContentPage
{
 int id;
 bool ocupada;
 List<ParticipacionModel> registros=new();
 public ParticipacionPage() { InitializeComponent(); Limpiar(); }
 protected override async void OnAppearing() { base.OnAppearing(); await CargarAsync(); }
 // Cambia de dos columnas a dos filas en pantallas pequeñas.
 void OnSizeChanged(object? s,EventArgs e)
 {
  bool movil=Width<720;
  Paneles.ColumnDefinitions.Clear(); Paneles.RowDefinitions.Clear();
  Paneles.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
  if(!movil) Paneles.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
  Paneles.RowDefinitions.Add(new RowDefinition(movil ? new GridLength(190) : GridLength.Star));
  if(movil) Paneles.RowDefinitions.Add(new RowDefinition(GridLength.Star));
  Grid.SetColumn(FormularioPanel,movil?0:1);Grid.SetRow(FormularioPanel,movil?1:0);
 }
 internal async Task CargarAsync()
 {
  try {
   var db=await BaseDatos.AbrirAsync();
   var miembros = await db.Table<MiembrosModel>().ToListAsync(); FMiembroId.ItemsSource=miembros;var actividades = await db.Table<ActividadesModel>().ToListAsync(); FActividadId.ItemsSource=actividades;
   registros=await db.Table<ParticipacionModel>().ToListAsync(); Filtrar();
  } catch(Exception ex) { Error("No se pudo cargar: "+ex.Message); }
 }
 void OnBuscar(object? s,TextChangedEventArgs e) { if(Lista!=null) Filtrar(); }
 void Filtrar()
 {
  string q=Buscar.Text?.Trim() ?? "";
  var lista=registros.Where(x=>q.Length==0 || x.MiembroId.ToString().Contains(q) || x.ActividadId.ToString().Contains(q)).ToList();
  Lista.ItemsSource=lista;Conteo.Text=$"{lista.Count} registros · selecciona para editar";
 }
 void OnSeleccionar(object? s,SelectionChangedEventArgs e)
 {
  if(e.CurrentSelection.FirstOrDefault() is not ParticipacionModel x) return;
  id=x.Id;TituloFormulario.Text=$"Editar registro #{id}";
  FMiembroId.SelectedItem=((IEnumerable<MiembrosModel>?)FMiembroId.ItemsSource)?.FirstOrDefault(v=>v.Id==x.MiembroId);FActividadId.SelectedItem=((IEnumerable<ActividadesModel>?)FActividadId.ItemsSource)?.FirstOrDefault(v=>v.Id==x.ActividadId);FFecha.Date=x.Fecha;FHoras.Text=x.Horas.ToString(CultureInfo.CurrentCulture);FXp.Text=x.Xp.ToString(CultureInfo.CurrentCulture);FAprobada.IsToggled=x.Aprobada;
  Mensaje.Text="";
 }
 void Limpiar() { id=0; if(Lista!=null) Lista.SelectedItem=null; FMiembroId.SelectedIndex=-1;FActividadId.SelectedIndex=-1;FFecha.Date=DateTime.Today;FHoras.Text="0";FXp.Text="0";FAprobada.IsToggled=false; TituloFormulario.Text="Nuevo registro";Mensaje.Text=""; }
 void OnNuevo(object? s,EventArgs e)=>Limpiar();
 bool Error(string texto) { Mensaje.Text=texto;return false; }
 async void OnGuardar(object? s,EventArgs e)=>await GuardarAsync();
 internal async Task<bool> GuardarAsync()
 {
  if(ocupada) return false;ocupada=true;
  try {
   var db=await BaseDatos.AbrirAsync();
   var x=new ParticipacionModel { Id=id, MiembroId=(FMiembroId.SelectedItem as MiembrosModel)?.Id ?? 0, ActividadId=(FActividadId.SelectedItem as ActividadesModel)?.Id ?? 0, Fecha=FFecha.Date ?? DateTime.Today, Horas=Convert.ToDecimal(FHoras.Text, CultureInfo.CurrentCulture), Xp=Convert.ToInt32(FXp.Text, CultureInfo.CurrentCulture), Aprobada=FAprobada.IsToggled };
   if(x.MiembroId==0 || x.ActividadId==0) return Error("Selecciona un miembro y una actividad.");
 if(x.Horas<=0 || x.Xp<0) return Error("Las horas deben ser positivas y los XP no negativos.");
 if(await db.FindAsync<MiembrosModel>(x.MiembroId)==null || await db.FindAsync<ActividadesModel>(x.ActividadId)==null) return Error("La actividad o el miembro ya no existe.");
 if(await db.Table<ParticipacionModel>().Where(v=>v.MiembroId==x.MiembroId && v.ActividadId==x.ActividadId && v.Id!=x.Id).CountAsync()>0) return Error("Ya existe participación para este miembro y esta actividad.");
   // Id cero inserta; un Id existente actualiza el registro seleccionado.
   if(x.Id==0) await db.InsertAsync(x); else { if(await db.UpdateAsync(x)!=1) return Error("El registro ya no existe."); }
   await CargarAsync();Limpiar();Mensaje.Text="Registro guardado correctamente.";return true;
  } catch(FormatException) { return Error("Revisa los campos numéricos."); }
  catch(OverflowException) { return Error("El número ingresado es demasiado grande."); }
  catch(Exception ex) { return Error("No se pudo guardar: "+ex.Message); }
  finally { ocupada=false; }
 }
 async void OnEliminar(object? s,EventArgs e)
 {
  if(id==0) { Error("Selecciona un registro primero.");return; }
  if(await DisplayAlertAsync("Eliminar registro","¿Deseas eliminar el registro seleccionado?","Eliminar","Cancelar")) await EliminarAsync();
 }
 internal async Task<bool> EliminarAsync()
 {
  if(ocupada || id==0) return false;ocupada=true;
  try { var db=await BaseDatos.AbrirAsync();
   if(await db.DeleteAsync<ParticipacionModel>(id)!=1) return Error("El registro ya no existe.");
   await CargarAsync();Limpiar();Mensaje.Text="Registro eliminado.";return true;
  } catch(Exception ex) { return Error("No se pudo eliminar: "+ex.Message); }
  finally { ocupada=false; }
 }
#if DEBUG
 // Este recorrido usa los controles reales y los mismos manejadores del usuario.
 internal async Task ProbarAsync()
 {
  await CargarAsync();Limpiar();await MainPage.CapturarAsync("13_participacion_lista");
  var db=await BaseDatos.AbrirAsync();int antes=await db.Table<ParticipacionModel>().CountAsync();
  FMiembroId.SelectedIndex=0;FActividadId.SelectedIndex=1;FHoras.Text="2";FXp.Text="20";FAprobada.IsToggled=true;
  if(!await GuardarAsync()) throw new Exception("Crear Participacion: "+Mensaje.Text);
  if(await db.Table<ParticipacionModel>().CountAsync()!=antes+1) throw new Exception("Insert no persistió Participacion");
  var creado=await db.Table<ParticipacionModel>().OrderByDescending(v=>v.Id).FirstAsync();
  Lista.SelectedItem=registros.Single(v=>v.Id==creado.Id);
  FHoras.Text="3";
  await MainPage.CapturarAsync("14_participacion_edicion");
  if(!await GuardarAsync()) throw new Exception("Editar Participacion: "+Mensaje.Text);
  Lista.SelectedItem=registros.Single(v=>v.Id==creado.Id);
  FHoras.Text="-1";
  if(await GuardarAsync()) throw new Exception("Validación ausente en Participacion");
  await MainPage.CapturarAsync("15_participacion_validacion");
  FHoras.Text="3";
  Buscar.Text="1";
  if(((IEnumerable<ParticipacionModel>)Lista.ItemsSource).Count()==0) throw new Exception("Buscar no devolvió resultados en Participacion");
  Buscar.Text="";
  if(!await EliminarAsync()) throw new Exception("Eliminar Participacion: "+Mensaje.Text);
  if(await db.Table<ParticipacionModel>().CountAsync()!=antes) throw new Exception("Delete no persistió Participacion");
 }
#endif
}
