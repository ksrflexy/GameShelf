using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace GameShelf
{
    internal sealed partial class MixDesk
    {
        // This check uses an ephemeral store, never opens Spotify and doesn't change audio.
        internal static void Smoke()
        {
            var store=new Dictionary<string,string>();
            Func<MixDesk> create=()=>new MixDesk(()=>{},k=>store.ContainsKey(k)?store[k]:"",
                (k,v)=>store[k]=v,App.Playlist,q=>true);
            Action<bool,string> expect=(ok,reason)=>{if(!ok)throw new InvalidOperationException(reason);};
            using(var host=new Form{ClientSize=new Size(W,H),ShowInTaskbar=false,AutoScaleMode=AutoScaleMode.None}){
                host.Show();
                using(var deck=create()){
                    host.Controls.Add(deck);deck.Show();deck.OnEnterPage();
                    expect(deck.adding,"Initial state");
                    deck.nameBox.Text="Invalid";deck.linkBox.Text="https://example.org/example";
                    deck.Add();expect(!deck.HasList,"Invalid playlist accepted");
                    for(int i=0;i<6;i++){
                        deck.Edit(true);
                        deck.nameBox.Text="Ses denemesi "+i;
                        deck.linkBox.Text="https://open.spotify.com/playlist/"+i.ToString("D22")+"?si=test";
                        deck.Add();
                    }
                    expect(deck.lists.Count==6&&deck.keys["down"].Enabled,"Pagination");
                    deck.MovePage(1);deck.SelectRow(4);
                    deck.Remove();expect(deck.lists.Count==5,"Local removal");
                    deck.SelectRow(2);
                    deck.EditNumber("78");deck.FinishNumber(true);
                    deck.Toggle(1);deck.SetColor(1);
                    expect(store["mix-options"]=="78,1,0,1","Saved options");
                    foreach(var size in new[]{new Size(W,H),new Size(820,553)}){
                        host.ClientSize=size;deck.Arrange();host.Refresh();Application.DoEvents();
                        using(var b=new Bitmap(deck.Width,deck.Height))deck.DrawToBitmap(b,deck.ClientRectangle);
                        foreach(var key in deck.keys.Values)if(key.Visible)
                            expect(deck.ClientRectangle.Contains(key.Bounds),"Out of bounds "+key.Name);
                    }
                }
                using(var loaded=create()){
                    host.Controls.Add(loaded);loaded.Show();loaded.OnEnterPage();
                    expect(loaded.selected==2&&loaded.theme==1&&loaded.cap==78&&!loaded.rules[1],"Restored options");
                    expect(loaded.lists.Count==5&&!loaded.adding&&loaded.audio==null,"Restored list");
                    while(loaded.HasList)loaded.Remove();
                    expect(loaded.adding&&loaded.nameBox.Visible,"Return to first run");
                }
                host.Close();
            }
        }
    }
}
