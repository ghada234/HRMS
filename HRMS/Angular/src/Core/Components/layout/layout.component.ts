import { DOCUMENT } from '@angular/common';
import { AfterViewInit, Component, Inject, OnInit } from '@angular/core';
import { LangChangeEvent, TranslateService } from '@ngx-translate/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { MenuItem } from 'src/app/models/MenuItem';
import { UserDecoded } from 'src/app/models/UserDecoded';
import { MenuService } from 'src/menu/menu.service';
import { SecurityService } from 'src/security/security.service';

declare var $:any;

@Component({
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.css']
})



export class LayoutComponent implements OnInit,AfterViewInit {
  menuitems:MenuItem[];
  User$:Observable<UserDecoded>;

  selectedLang:string="English";

  demo:string="demo1";
 

  



  // <script src="assets/js/dashboard-light.js"></script>
  // <script src="assets/js/data-table.js"></script>
  // <script src="assets/js/template.js"></script>
  // <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.10.2/dist/umd/popper.min.js" integrity="sha384-7+zCNj/IqJ95wo16oMtfsKbZ9ccEh31eOz1HGyDuCQ6wgnyJNSYdrPa03rtR1zdB" crossorigin="anonymous"></script>
//href="assets/css/demo1/style.min.css"

  constructor(private menuservice:MenuService,@Inject(DOCUMENT) private document: Document,public translate:TranslateService,private securityservice:SecurityService) { 
//add languages to translate services
translate.addLangs(['english', 'arabic']);
translate.setDefaultLang('english');


  }
  ngAfterViewInit(): void {
   
   
    // $.getScript("../assets/js/data-table.js")
    // <script src="assets/js/dashboard-light.js"></script>
    //  $.getScript("assets/vendors/core/core.js")
    // $.getScript("../assets/vendors/feather-icons/feather.min.js")
      
     $.getScript("../assets/js/template.js")
      // $.getScript("../assets/js/dashboard-dark.js")

  

  
  }

  ngOnInit(): void {
    this.getMenuItem();

    const theme = localStorage.getItem('theme');
    const lang=localStorage.getItem('lang')
    if (theme) {
      this.loadStyleAndChangLang(theme,lang);
    } else {
      this.loadStyleAndChangLang('style.min.css','english');
    }
    this.translate.onLangChange.subscribe((event: LangChangeEvent) => {
      console.log(event.lang);
      // i set language to observable
      this.securityservice.setlanguage(event.lang);
   

   

    });

    this.User$=this.securityservice.curentUser$;
  

  }

  getMenuItem(){
this.menuservice.getMenuItem().subscribe(res=>{
  this.menuitems=res;

})
  }

  loadStyleAndChangLang(stylename:string,lang:string){
    localStorage.setItem('theme',stylename);

    localStorage.setItem('lang',lang);

    const head = this.document.getElementsByTagName('head')[0];

    let themeLink = this.document.getElementById('theme') as HTMLLinkElement;
    if (themeLink) {
      themeLink.href = `assets/css/${this.demo}/${stylename}`;
    } else {
      const style = this.document.createElement('link');
      style.id = 'theme';
      style.rel = 'stylesheet';
      style.href = `assets/css/${this.demo}/${stylename}`;

      head.appendChild(style);
    }
    this.translate.use(lang);
    this.selectedLang=lang;

  }

  logOut(){
    this.securityservice.logout();
  }
addlighttheme(){
  console.log("hi")
  this.demo="demo1"
 
}

adddarktheme(){
  this.demo="demo2"
}


}
