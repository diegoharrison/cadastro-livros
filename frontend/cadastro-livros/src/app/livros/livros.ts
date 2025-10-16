// livros.component.ts
import { Component } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';

@Component({
  selector: 'app-livros',
  templateUrl: './livros.html',
  styleUrls: ['./livros.css']
})
export class Livros {
  livros = [
    { nome: 'O Senhor dos Anéis', autor: 'J.R.R. Tolkien', assunto: 'Fantasia' },
    { nome: '1984', autor: 'George Orwell', assunto: 'Distopia' },
    { nome: 'Dom Quixote', autor: 'Miguel de Cervantes', assunto: 'Aventura' }
  ];

  livroForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.livroForm = this.fb.group({
      nome: [''],
      autor: [''],
      assunto: ['']
    });
  }

  adicionarLivro() {
    this.livros.push(this.livroForm.value);
    this.livroForm.reset();
  }
}