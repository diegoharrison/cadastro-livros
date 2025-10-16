import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { RouterModule } from '@angular/router';

import { App } from './app';  
import { Livros } from './livros/livros';
import { Autores } from './autores/autores';
import { Assuntos } from './assuntos/assuntos';
import { routes } from './app.routes';
import { bootstrapApplication } from '@angular/platform-browser';
import { ReactiveFormsModule } from '@angular/forms';


@NgModule({
  imports: [
    BrowserModule,
    RouterModule.forRoot(routes),
    ReactiveFormsModule,
    Livros,
    Autores,
    Assuntos
  ],
  providers: [],
})
export class AppModule { }

bootstrapApplication(App);