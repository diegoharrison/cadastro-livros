import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-assuntos',
  templateUrl: './assuntos.html',
  styleUrls: ['./assuntos.css']
})
export class Assuntos implements OnInit {
  assuntos: any[] = []; // Aqui você vai armazenar os dados dos assuntos

  ngOnInit(): void {
    // Simulando os dados de assuntos
    this.assuntos = [
      { id: 1, descricao: 'Assunto 1' },
      { id: 2, descricao: 'Assunto 2' }
    ];
  }
}