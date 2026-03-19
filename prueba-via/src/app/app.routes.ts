import { Routes } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { PeliculasListComponent } from './peliculas/peliculas-list/peliculas-list.component';
import { PeliculasFormComponent } from './peliculas/peliculas-form/peliculas-form.component';
import { SalasListComponent } from './salas/salas-list/salas-list.component';
import { SalasFormComponent } from './salas/salas-form/salas-form.component';

export const routes: Routes = [
{ path: 'login', component: LoginComponent },
{ path: 'dashboard', component: DashboardComponent },
{ path: '', redirectTo: 'login', pathMatch: 'full' },
{ path: 'peliculas', component: PeliculasListComponent },
{ path: 'peliculas/nuevo', component: PeliculasFormComponent },
{ path: 'peliculas/editar/:id', component: PeliculasFormComponent }, 
{ path: 'salas', component: SalasListComponent },
{ path: 'salas/nueva', component: SalasFormComponent },
{ path: 'salas/editar/:id', component: SalasFormComponent }


];
