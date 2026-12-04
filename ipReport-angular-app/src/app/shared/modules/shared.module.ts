import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { UiModule } from './ui.module';

const sharedModules = [
  CommonModule,
  ReactiveFormsModule,
  UiModule
];

@NgModule({
  imports: sharedModules,
  exports: sharedModules
})
export class SharedModule {}
