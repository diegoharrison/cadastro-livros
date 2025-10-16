import { Routes } from '@angular/router';

// Importação dos componentes criados
import { Livros } from './livros/livros';
import { Autores } from './autores/autores';
import { Assuntos } from './assuntos/assuntos';

// Definição das rotas do aplicativo
export const routes: Routes = [
  { path: '', redirectTo: '/livros', pathMatch: 'full' },  
  { path: 'livros', component: Livros },  
  { path: 'autores', component: Autores },  
  { path: 'assuntos', component: Assuntos },  
];