import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-autores',
  templateUrl: './autores.html',
  styleUrls: ['./autores.css']
})
export class Autores implements OnInit {
  autores: any[] = []; // Aqui você vai armazenar os dados dos autores

  ngOnInit(): void {
    // Simulando os dados de autores
    this.autores = [
      { id: 1, nome: 'Autor 1' },
      { id: 2, nome: 'Autor 2' }
    ];
  }
}
