import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { SalaryPayslip } from 'src/app/models/SalaryPaySlip';

@Component({
  selector: 'app-payslipforsalary',
  templateUrl: './payslipforsalary.component.html',
  styleUrls: ['./payslipforsalary.component.css']
})
export class PayslipforsalaryComponent implements OnInit,OnChanges {
  @Input() salarypayslip: SalaryPayslip;
  timeoutId:any;
  constructor() { }
  ngOnChanges(changes: SimpleChanges): void {
    if (this.timeoutId) {
      clearTimeout(this.timeoutId); // Clear any existing timeouts
    }
    this.timeoutId = setTimeout(() => {
      this.printsalarypayslip();
    }, 1000);
  }

  ngOnInit(): void {
  }

  printsalarypayslip(){

    let name = this.salarypayslip.id;
    let printContents, popupWin;
    printContents = document.getElementById('salarypayslip').innerHTML;
    popupWin = window.open('', '_blank', 'top=0,left=0,height=100%,width=auto');
    popupWin.document.open();
    popupWin.document.write(`
        <html>
          <head>
            <title>${name}</title>
            <style>
            @page { size: auto;  margin: 0mm;  margin-top:60px;}
            @media print {
              * {
                  font-family: Arial, sans-serif;
                  font-size: 12pt;
             
                  
              }
            }
              .payslip {
               
                padding: 20px;
                border-radius: 5px;
                box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
              
            }
            
            .payslip-header {
                text-align: center;
                margin-bottom: 20px;
            }
            
            .payslip-header h2 {
                font-size: 18pt;
                margin: 0;
                color: #333;
            }
            
            .payslip-table {
                width: 100%;
                border-collapse: collapse;
                margin-bottom: 20px;
              
            }
            
            .payslip-table th,
            .payslip-table td {
                padding: 10px;
                text-align: left;
                border-bottom: 1px solid #ccc;
            }
            
            .payslip-table th {
                background-color: #f7f7f7 !important;
                font-weight: bold;
                color: #000;
                -webkit-print-color-adjust: exact;
                -moz-print-color-adjust: exact;
                print-color-adjust: exact; 
            }
            
            .payslip-table td:first-child {
                font-weight: bold;
            }
            
       
            
            .payslip-footer {
                text-align: right;
                font-size: 10pt;
                color: #888;
            }

          
           
           
            </style>
            <script>
            function loadHandler(){

            var is_chrome = function () { return Boolean(window.chrome); }
        if(is_chrome)
        {
           window.print();
           setTimeout(function(){window.close();}, 1000);
           //give them 10 seconds to print, then close
        }
        else
        {
           window.print();
           window.close();
        }
        }
        </script>
          </head>
      <body onload="loadHandler()">${printContents}</body>
        </html>
    `
    );
    popupWin.document.close();
  }

  }


