"""Fresh offline Graphify AST/Markdown with reviewed project semantics.
Never executes the game or external APIs. Run with graphify 0.9.66.
--prepare-ast warms the structural cache; --force permits intentional shrink.
"""
from pathlib import Path
from collections import Counter
from datetime import datetime, timezone
from contextlib import redirect_stdout, redirect_stderr
from io import StringIO
import argparse, hashlib, json, os, re, subprocess, sys
from urllib.parse import unquote
from graphify.extract import collect_files, extract
from graphify.build import build_from_json
from graphify.cluster import cluster, score_all
from graphify.analyze import god_nodes, surprising_connections, suggest_questions
from graphify.export import to_json, to_html
from graphify.report import generate
from graphify.diagnostics import diagnose_extraction
from graphify.detect import save_manifest
R=Path(__file__).resolve().parents[2]
if os.name=='nt' and not str(R).startswith('\\\\?\\'):
 R=Path('\\\\?\\'+str(R))
O=Path(os.environ.get('DSS_GRAPH_OUTPUT') or ('D:/DeepSpaceSaga/artifacts/validation/graphify/'+datetime.now(timezone.utc).strftime('%Y%m%dT%H%M%S')))
O.mkdir(parents=True,exist_ok=True)
EP='DB/Board/EP-0010-combat-reports'
OBSERVED_EP='DB/Board/EP-0011-short-fixes'
POINT_EP='DB/Board/EP-0012-combat-rebuild'
MODULE_EP='DB/Board/EP-0009-battle'
TUNING_EP='DB/Board/EP-0013-debug-tuning-panel'
PANELS_EP='DB/Board/EP-0014-module-panels'
TACTICAL_EP='DB/Board/EP-0015-tactical-carrier-battle'
SKINS_EP='DB/Board/EP-0016-tactical-battle-skins'
INITIATIVE_EP='DB/Board/EP-0017-pilot-initiative'
UI_EP='DB/Board/EP-0019-tactical-battle-ui-redesign'
GEOGRAPHY_EP='DB/Board/EP-0018-map-geography-and-scale'
MECHANICS_EP='DB/Board/EP-0020-tactical-battle-mechanics'
XENON_EP='DB/Board/EP-0022-tactical-battle-xenon-star'
PILOT_EP='DB/Board/EP-0023-pilot-card-commands'
TABLETOP_EP='DB/Board/EP-0024-battle-field-redesign'
CLIENT_TABLETOP_EP='DB/Board/EP-0026-tabletop-client-ui'
POSTBATTLE_RESULTS_EP='DB/Board/EP-0042-postbattle-results-and-loot'
MAP_HISTORY_EPS=['DB/Board/EP-0002-procedural-solar-system','DB/Board/EP-0003-station-clusters-and-trade-geography','DB/Board/EP-0004-ai-territories-and-map-environment']
EXCLUDED={**{POSTBATTLE_RESULTS_EP+'/'+name+'.md':'final graph/publication ledger' for name in ('DocumentationImpact','Tickets','FinalValidation')},
 POSTBATTLE_RESULTS_EP+'/EP-0042-US-0007-project-documentation/EP-0042-US-0007-TK-0001-docs-and-graph/EP-0042-US-0007-TK-0001-docs-and-graph.md':'final graph publication receipt',
 **{'DB/Board/EP-0036-demo-bounties-and-loot/'+name+'.md':'final graph/publication ledger' for name in ('ExecutionStatus','DocumentationImpact','AcceptanceCoverage','Tickets','FinalValidation')},
 'DB/Board/EP-0036-demo-bounties-and-loot/EP-0036-US-0005-documentation/EP-0036-US-0005-TK-0002-board-status/EP-0036-US-0005-TK-0002-board-status.md':'final graph publication receipt','DB/Board/EP-0035-demo-pirate-encounters/EP-0035-US-0006-documentation/EP-0035-US-0006-TK-0002-board-status/EP-0035-US-0006-TK-0002-board-status.md':'final graph publication receipt',**{'DB/Board/EP-0035-demo-pirate-encounters/'+name+'.md':'final graph/publication ledger' for name in ('ExecutionStatus','ExecutionHistory','DocumentationImpact','FinalValidation','Tickets','ReviewFindings')},
**{'DB/Board/EP-0033-demo-company-services/'+name+'.md':'final graph/publication ledger' for name in ('ExecutionStatus','DocumentationImpact','FinalValidation','AcceptanceCoverage','Tickets')},
 'DB/Board/EP-0033-demo-company-services/EP-0033-US-0006-documentation/EP-0033-US-0006-TK-0002-board-status/EP-0033-US-0006-TK-0002-board-status.md':'final graph publication receipt',
**{CLIENT_TABLETOP_EP+'/'+name+'.md':'graph/publication ledger' for name in ('ExecutionStatus','DocumentationImpact','AcceptanceCoverage','Tickets')},
 CLIENT_TABLETOP_EP+'/EP-0026-US-0010-project-documentation/EP-0026-US-0010-TK-0001-project-docs/EP-0026-US-0010-TK-0001-project-docs.md':'final graph publication receipt',
 **{TABLETOP_EP+'/'+name+'.md':'final graph/publication ledger' for name in ('ExecutionStatus','DocumentationImpact','FinalValidation','AcceptanceCoverage','Tickets')},
 TABLETOP_EP+'/EP-0024-US-0010-project-documentation/EP-0024-US-0010-TK-0001-docs/EP-0024-US-0010-TK-0001-docs.md':'final graph publication receipt',
 **{MECHANICS_EP+'/'+name+'.md':'final graph/publication ledger' for name in ('ExecutionStatus','DocumentationImpact','FinalValidation','Tickets')},
 **{PILOT_EP+'/'+name+'.md':'graph/publication ledger' for name in ('ExecutionStatus','Tickets')},
 PILOT_EP+'/EP-0023-US-0008-project-documentation/EP-0023-US-0008-TK-0001-docs/EP-0023-US-0008-TK-0001-docs.md':'final graph publication receipt',
 **{XENON_EP+'/'+name+'.md':'graph/publication ledger' for name in ('ExecutionStatus','Tickets')},
 XENON_EP+'/EP-0022-US-0007-reconcile-documentation/EP-0022-US-0007-TK-0001-sync-contracts-and-evidence/EP-0022-US-0007-TK-0001-sync-contracts-and-evidence.md':'final graph publication receipt',
 MECHANICS_EP+'/EP-0020-US-0013-project-documentation/EP-0020-US-0013-TK-0004-build-card-documentation/EP-0020-US-0013-TK-0004-build-card-documentation.md':'final graph publication receipt',
 UI_EP+'/ExecutionStatus.md':'publication ledger', UI_EP+'/DocumentationImpact.md':'graph impact ledger', **{GEOGRAPHY_EP+'/'+name+'.md':'final graph/publication ledger' for name in ('ImplementationStatus','DocumentationImpact','Tickets')},
 GEOGRAPHY_EP+'/EP-0018-US-0009-project-documentation/EP-0018-US-0009-TK-0003-documentation-navigation/EP-0018-US-0009-TK-0003-documentation-navigation.md':'final graph publication receipt',
 **{INITIATIVE_EP+'/'+name+'.md':'final graph/publication ledger' for name in ('ExecutionStatus','DocumentationImpact')},
 INITIATIVE_EP+'/EP-0017-US-0004-project-documentation/EP-0017-US-0004-TK-0001-current-contracts-and-evidence/EP-0017-US-0004-TK-0001-current-contracts-and-evidence.md':'final graph publication ticket',
 SKINS_EP+'/ExecutionStatus.md':'publication and graph evidence ledger',
 SKINS_EP+'/EP-0016-US-0004-project-documentation/EP-0016-US-0004-TK-0001-update-contracts-and-graph/EP-0016-US-0004-TK-0001-update-contracts-and-graph.md':'graph publication receipt',
 **{TACTICAL_EP+'/'+name+'.md':'execution/evidence ledger written with graph' for name in ('ExecutionStatus','FinalValidation','AcceptanceCoverage','Tickets')},PANELS_EP+'/ExecutionStatus.md':'publication ledger updated after graph',
 PANELS_EP+'/PublicationStatus.md':'publication ledger updated after graph',
 PANELS_EP+'/DocumentationImpact.md':'impact audit updated after graph',
 PANELS_EP+'/FinalValidation.md':'validation audit updated after graph',
 TUNING_EP+'/ExecutionStatus.md':'publication/evidence ledger updated alongside graph',
 TUNING_EP+'/PublicationStatus.md':'publication ledger updated alongside graph',
 TUNING_EP+'/DocumentationImpact.md':'final impact audit updated alongside graph',
 TUNING_EP+'/FinalValidation.md':'final evidence audit updated alongside graph',
 'DB/Documentation/06-Tooling/GraphifyRebuild.md':'describes generated graph itself',
 'DB/Board/EP-0012-combat-rebuild/EP-0012-US-0020-bugs/ExecutionStatus.md':'US20 evidence updated alongside graph',
 'DB/Documentation/README.md':'navigation index updated alongside graph',
 'DB/Documentation/06-Tooling/Graphify.md':'describes generated graph itself',
 EP+'/ImplementationStatus.md':'execution status updated alongside graph',
 OBSERVED_EP+'/ImplementationStatus.md':'execution status updated alongside graph',
 POINT_EP+'/ImplementationStatus.md':'execution status updated alongside graph',
 POINT_EP+'/PublicationStatus.md':'publication ledger updated alongside graph',
}
def dump(n,v): (O/n).write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def txt(p): return (R/p).read_text(encoding='utf-8-sig')
def slug(s):
 v=re.sub('[^a-z0-9]+','_',s.lower()).strip('_')
 if any(ord(c)>127 for c in s):v+='_'+hashlib.sha256(s.encode('utf-8')).hexdigest()[:12]
 return v.strip('_') or 'unnamed'
def nid(p,e): return slug(str(Path(p).with_suffix('')))+'_'+slug(e)
def main():
 a=argparse.ArgumentParser(description=__doc__); a.add_argument('--prepare-ast',action='store_true'); a.add_argument('--dry-run',action='store_true'); a.add_argument('--force',action='store_true'); args=a.parse_args()
 code=sorted(p for p in collect_files(R,root=R) if p.suffix in ('.cs','.py') and 'graphify-out' not in p.parts)
 docs=sorted(set((R/'DB'/'Documentation').rglob('*.md')) | {p for ep in [MODULE_EP, EP, OBSERVED_EP, POINT_EP, TUNING_EP, PANELS_EP, TACTICAL_EP, SKINS_EP, INITIATIVE_EP, GEOGRAPHY_EP, UI_EP, MECHANICS_EP, XENON_EP, PILOT_EP, TABLETOP_EP, CLIENT_TABLETOP_EP, 'DB/Board/EP-0032-demo-campaign-continuity', 'DB/Board/EP-0033-demo-company-services', 'DB/Board/EP-0034-demo-transport-contracts', 'DB/Board/EP-0035-demo-pirate-encounters', 'DB/Board/EP-0036-demo-bounties-and-loot', 'DB/Board/EP-0037-demo-voyage-economy', 'DB/Board/EP-0038-demo-pilot-progression', 'DB/Board/EP-0039-demo-cluster-story', 'DB/Board/EP-0040-demo-campaign-onboarding', 'DB/Board/EP-0041-demo-validation-and-release', POSTBATTLE_RESULTS_EP, 'DB/Board/EP-0043-demo-ambush-prologue', *MAP_HISTORY_EPS] for p in (R/ep).rglob('*.md')} | {R/'AGENTS.md',R/'CLAUDE.md'} | set((R/'tools').rglob('README.md')) | set((R/'tools').rglob('EP0013.md')) | {R/'src/DeepSpaceSaga.Client/Skins/README.md'})
 docs=[p for p in docs if not {'bin','obj'} & set(p.parts)]
 docs=[p for p in docs if p.relative_to(R).as_posix() not in EXCLUDED and ('evidence' not in p.relative_to(R).parts or p.relative_to(R).as_posix() in {POINT_EP+'/evidence/balance.md',POINT_EP+'/evidence/native.md'})]
 print(f'Corpus: {len(code)} code files, {len(docs)} Markdown files; aggregated HTML above 5000 nodes.',flush=True)
 ast_log=StringIO()
 with redirect_stdout(ast_log), redirect_stderr(ast_log):
  ast=extract(code,cache_root=O/'cache',root=R,parallel=False)
 ast_output=ast_log.getvalue();print(ast_output,end='',flush=True)
 (O/'ast-extraction.log').write_text(ast_output,encoding='utf-8')
 ast_warnings=[line for line in ast_output.splitlines() if 'warning:' in line.lower()]
 dump('ast-warnings.json',dict(warnings=ast_warnings,meaning='Parser coverage limitations; not C# compiler failures. Do not claim complete extraction of warned files.'))
 if ast.get('failed_sources'):raise ValueError('AST failed sources: '+str(ast['failed_sources']))
 if args.prepare_ast: print(len(ast['nodes']),len(ast['edges'])); return
 ns=list(ast['nodes']); es=list(ast['edges']); containers={}; semantic_files=[]; headings=links=0
 for e in es:e.setdefault('confidence_score',1.0 if e.get('confidence')=='EXTRACTED' else .85)
 def node(p,label,e='file',kind='document',line=1,**extra):
  n=dict(id=nid(p,e),label=label,file_type=kind,source_file=p,source_location=f'L{line}',_origin='dss_structure',**extra);ns.append(n);return n['id']
 def edge(s,t,rel,p,line=1,conf='EXTRACTED',rationale=None):
  e=dict(source=s,target=t,relation=rel,confidence=conf,confidence_score=1.0 if conf=='EXTRACTED' else .85,source_file=p,source_location=f'L{line}',weight=1.0,_origin='dss_structure' if rel in ('contains','references') else 'dss_curated_semantic')
  if rationale:e['rationale']=rationale
  es.append(e)
 for p in code+docs:
  path=p.relative_to(R).as_posix();containers[path]=node(path,path,kind='code' if p in code else 'document')
 for n in ast['nodes']:
  p=str(n.get('source_file','')).replace('\\','/')
  if p in containers: edge(containers[p],n['id'],'contains',p)
 for p in docs:
  path=p.relative_to(R).as_posix(); lines=txt(path).splitlines(); front={}
  if lines and lines[0]=='---':
   for line in lines[1:]:
    if line=='---':break
    m=re.match(r'^(source_url|captured_at|author|contributor):\s*(.+)$',line)
    if m:front[m[1]]=m[2].strip('\"\x27')
  if front:
   next(n for n in ns if n['id']==containers[path]).update(front)
  for i,line in enumerate(lines,1):
   m=re.match(r'^#{1,6}\s+(.+)',line)
   if m:
    h=node(path,m[1].strip(),'heading_'+m[1],line=i,**front);edge(containers[path],h,'contains',path,i);headings+=1
   for m in re.finditer(r'(?<!!)\[[^\]]+\]\(([^)]+)\)',line):
    target=unquote(m[1].strip('<>').split('#')[0])
    if not target or re.match(r'^[a-z]+:',target,re.I):continue
    try:relative=(p.parent/target).resolve().relative_to(R).as_posix()
    except ValueError:continue
    if relative in containers:edge(containers[path],containers[relative],'references',path,i);links+=1
 evidence=[
 ('src/DeepSpaceSaga.Contracts/TacticalBattleSnapshot.cs','record TacticalBattleSnapshot','Immutable tactical session view','contract'),
 ('src/DeepSpaceSaga.Engine/TacticalBattle/Content/TacticalBattleContentLoader.cs','public static TacticalBattleCatalog Load','Validated tactical catalog','catalog'),
 ('src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs','public TacticalBattleResponse Move','Revision-checked move and fire','authority'),
 ('src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs','ImmutableArray<TacticalUnitSnapshot> Units','Authoritative tactical snapshot projection','projection'),
 ('src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs','StartTacticalBattleAsync','Local session transport','transport'),
 ('src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFlow.cs','class TacticalBattleFlow','Client modal session flow','flow'),
 ('src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleSetupScreen.cs','class TacticalBattleSetupScreen','Scenario, tactic and loadout form','setup'),
 ('src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs','CaptureFrame','Tactical screen frame capture','screen'),
 ('src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.cs','internal static void Draw','Tactical battle renderer','renderer'),
 ('src/DeepSpaceSaga.Engine/Scenario/LegacyCombatSaveReader.cs','ExtractWorld','Legacy save extraction boundary','legacy'),
 ('src/DeepSpaceSaga.Engine/Scenario/SaveMigration20.cs','WorldOnly','Save20 world-only projection','save')]
 mechanisms={}
 for p,token,label,key in evidence:
  line=next((i for i,s in enumerate(txt(p).splitlines(),1) if token in s),None)
  if line is None:raise ValueError('Semantic evidence changed: '+p+': '+token)
  n=node(p,label,'mechanism_'+key,'rationale',line,rationale='Selective reviewed mechanism grounded in this source; navigation evidence only.'); ns[-1]['_origin']='dss_curated_semantic';mechanisms[key]=n;semantic_files.append(p);edge(containers[p],n,'implements',p,line)
 flow=[('catalog','authority'),('authority','projection'),('projection','contract'),('authority','transport'),('transport','flow'),('flow','setup'),('flow','screen'),('screen','renderer'),('legacy','save')]
 for s,t in flow:
  p=next(x[0] for x in evidence if x[3]==s);edge(mechanisms[s],mechanisms[t],'shares_data_with',p,conf='INFERRED',rationale='Reviewed EP-0015 architecture mapping, not a measured execution trace.')
 spec='DB/Documentation/04-Engineering/TacticalBattle.md'
 if spec in containers:
  for key in mechanisms:edge(containers[spec],mechanisms[key],'conceptually_related_to',spec,conf='INFERRED',rationale='Selective implementation mapping to the tactical battle specification.')
 hyper=[dict(id='ep0015_tactical_flow',label='Tactical battle command and view flow',nodes=[mechanisms[k] for k in ('authority','projection','contract','transport','flow','screen')],relation='participate_in',confidence='INFERRED',confidence_score=.85,source_file='src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs',source_location='L1')]
 semantic_dir=Path(os.environ.get('DSS_GRAPH_SEMANTICS',str(O.parent)))
 semantic_paths=sorted(semantic_dir.glob('graph-semantic-*.json'))
 if not semantic_paths:raise ValueError('Fresh host-agent semantic fragments required in DSS_GRAPH_SEMANTICS')
 fragment=dict(nodes=[],input_sha256={},chunks=len(semantic_paths))
 for chunk_index,semantic_path in enumerate(semantic_paths):
  chunk=json.loads(semantic_path.read_text(encoding='utf-8-sig'))
  def relative(source):
   p=Path(source)
   return p.resolve().relative_to(R).as_posix() if p.is_absolute() else p.as_posix()
  for source,expected in chunk['input_sha256'].items():
   actual=Path(source) if Path(source).is_absolute() else R/source
   if sha(actual)!=expected:raise ValueError('Semantic input changed; re-extract: '+source)
   if actual.resolve().is_relative_to(R):fragment['input_sha256'][relative(source)]=expected
  mapping={n['id']:f'dss_host_{chunk_index}_'+n['id'] for n in chunk['nodes']}
  for n in chunk['nodes']:
   n=dict(n);n['id']=mapping[n['id']];n['source_file']=relative(n['source_file']);n['_origin']='dss_dss_host_semantic'
   if n.get('file_type') not in {'code','document','paper','image','rationale','concept'}:raise ValueError('Invalid semantic node type')
   ns.append(n);fragment['nodes'].append(n)
   if n['source_file'] in containers:edge(containers[n['source_file']],n['id'],'conceptually_related_to',n['source_file'],int(str(n.get('source_location') or 'L1')[1:]),conf='INFERRED',rationale='Fresh host-reviewed source concept; navigation, not runtime evidence.')
  for e in chunk['edges']:
   e=dict(e);e['source']=mapping.get(e['source'],e['source']);e['target']=mapping.get(e['target'],e['target']);e['source_file']=relative(e['source_file']);e['_origin']='dss_dss_host_semantic'
   if e['confidence']=='EXTRACTED' and e['confidence_score']!=1.0:raise ValueError('Invalid extracted confidence')
   es.append(e)
  for h in chunk.get('hyperedges',[]):
   h=dict(h);h['id']=f'dss_host_{chunk_index}_'+h['id'];h['nodes']=[mapping.get(n,n) for n in h['nodes']];h['source_file']=relative(h['source_file']);hyper.append(h)
 ns=list({n['id']:n for n in ns}.values());ids={n['id'] for n in ns};pruned=[e for e in es if e.get('source') not in ids or e.get('target') not in ids];es=[e for e in es if e.get('source') in ids and e.get('target') in ids and e['source']!=e['target']]
 unlocated=[];bad=[];missing=[];linecounts={}
 for n in ns+es:
  p=n.get('source_file');loc=n.get('source_location')
  if not p:
   if 'id' in n:unlocated.append(n['id'])
   continue
  if not (R/p).is_file():missing.append(p);continue
  if p not in linecounts:linecounts[p]=max(1,len(txt(p).splitlines()))
  m=re.match(r'^L(\d+)',str(loc))
  if m and not 1<=int(m[1])<=linecounts[p]:bad.append(dict(source_file=p,source_location=loc))
 if bad or missing:raise ValueError(f'Invalid source evidence: {len(missing)} missing, {len(bad)} invalid locations: {bad[:3]}')
 ex=dict(nodes=ns,edges=es,hyperedges=hyper,input_tokens=None,output_tokens=None,token_usage_status='unmeasured host-agent extraction');G=build_from_json(ex,root=R,directed=False)
 if not G:raise ValueError('Refusing empty graph')
 # Canonicalization can merge a file container and its sole declaration, turning
 # their original contains edge into a self-loop. Audit and remove those only
 # from the derived graph; extraction.json retains the original relationships.
 canonical_selfloops=[(s,t) for s,t in G.edges() if s==t]
 G.remove_edges_from(canonical_selfloops)
 if args.dry_run:
  print(json.dumps(dict(nodes=G.number_of_nodes(),edges=G.number_of_edges(),missing_sources=len(missing),invalid_locations=len(bad),pruned_unresolved=len(pruned),unlocated_references=len(unlocated),canonical_selfloops_pruned=len(canonical_selfloops))),flush=True);return
 c=cluster(G);co=score_all(G,c);labels={}
 for k,members in c.items():
  counts=Counter(str(G.nodes[n].get('source_file','')).replace('\\','/').split('/')[1] for n in members if '/' in str(G.nodes[n].get('source_file','')))
  family=counts.most_common(1)[0][0] if counts else ''
  readable={'DeepSpaceSaga.Engine':'Engine simulation','DeepSpaceSaga.Client':'Client interface','DeepSpaceSaga.Contracts':'Snapshot contracts','DeepSpaceSaga.Engine.LocalClient':'Local session transport','DeepSpaceSaga.Client.Tests':'Client verification','DeepSpaceSaga.Engine.Tests':'Engine verification','EP-0020-tactical-battle-mechanics':'Tactical battle mechanics','EP-0015-tactical-carrier-battle':'Tactical carrier battle','EP-0017-pilot-initiative':'Pilot initiative','EP-0016-tactical-battle-skins':'Tactical battle skins','EP-0010-combat-reports':'Historical combat report planning','EP-0012-combat-rebuild':'Point combat contract','EP-0009-battle':'Historical module combat','04-Engineering':'Engineering documentation','02-FirstRelease':'Release requirements','01-Requirements':'Gameplay requirements'}
  labels[k]=readable.get(family,family.replace('DeepSpaceSaga.','').replace('-',' ') or 'Shared references')+f' {k}'
 head=subprocess.check_output(['git','rev-parse','HEAD'],cwd=R,text=True).strip()
 if not to_json(G,c,str(O/'graph.json'),force=args.force,built_at_commit=head,community_labels=labels):raise SystemExit('Fresh graph shrank: inspect scope and use --force only if intentional.')
 if not to_html(G,c,str(O/'graph.html'),community_labels=labels,node_limit=5000):raise SystemExit('HTML export failed')
 html=(O/'graph.html').read_text(encoding='utf-8')
 note='<aside id="dss-graph-scope" style="position:fixed;bottom:8px;right:8px;max-width:440px;z-index:9999;background:#17212b;color:#e7edf3;padding:10px;border:1px solid #668095;font:12px sans-serif">DSS navigation only. Fresh AST and Markdown structure; fresh reviewed project semantics. Aggregated community view; full data in graph.json. Does not prove gameplay, FPS, or human acceptance.</aside>'
 html=re.sub(r'(<body[^>]*>)',lambda m:m[1]+note,html,count=1)
 (O/'graph.html').write_text(html,encoding='utf-8')
 hashes={p.relative_to(R).as_posix():sha(p) for p in code+docs};d=dict(total_files=len(hashes),total_words=sum(len(txt(p).split()) for p in hashes),files=dict(code=[p.relative_to(R).as_posix() for p in code],document=[p.relative_to(R).as_posix() for p in docs]))
 report=generate(G,c,co,labels,god_nodes(G),surprising_connections(G,c),d,dict(input=0,output=0),str(R),suggested_questions=suggest_questions(G,c,labels),built_at_commit=head)
 report=re.sub(r'- Token cost:.*', '- Token cost: unmeasured host-agent usage (see cost.json)', report)
 report=report.replace('Run `graphify update .` after code changes (no API cost).','Rebuild this selected corpus with `tools/graphify/rebuild.py`; AST/Markdown extraction is offline and curated semantic evidence tokens are revalidated.')
 prefix='# DSS fresh structural and host-agent semantic graph\n\nFresh AST covers selected code. Markdown headings/links are structural evidence. Fresh host-agent fragments cover the explicit source hashes listed in semantic-coverage.json; coverage is selective and recorded per run. Remaining Board/code semantics are selective, including validated EP15 tactical mechanisms. Historical combat documentation appears as Board history. No image extraction or external API runs. Token usage is unmeasured. Navigation does not establish gameplay, FPS, physical input, audio or human acceptance. HTML aggregates communities; JSON contains the complete graph. Recorded HEAD is pre-export; hashes describe the actual working tree, including concurrent documentation curation.\n\n'
 prefix+='Reproduce with tools/graphify/rebuild.py and the fresh DSS_GRAPH_SEMANTICS fragments; choose DSS_GRAPH_OUTPUT outside the repository. --dry-run validates without exporting.\n\n'
 if ast_warnings:prefix+='AST coverage warnings (see ast-warnings.json):\n\n'+'\n'.join('- '+line.strip() for line in ast_warnings)+'\n\n'
 prefix+=f'Audit: {len(pruned)} unresolved AST endpoint edges were explicitly pruned; {len(unlocated)} reference-only symbols have no local declaration location. Canonicalization produced {len(canonical_selfloops)} self-loops, removed from the derived graph. The undirected export combines some relations and canonicalizes equivalent nodes; extraction.json retains original non-loop relationships. See diagnostics.json and the dedicated audit sidecars before interpreting absence of a path.\n\n'
 (O/'GRAPH_REPORT.md').write_text(prefix+report,encoding='utf-8');dump('extraction.json',ex);dump('.graphify_labels.json',labels);dump('community-cohesion.json',co);dump('diagnostics.json',diagnose_extraction(ex,directed=False,root=R));dump('pruned-unresolved-edges.json',dict(reason='AST references without declared endpoints; not invented as facts',edges=pruned));dump('unlocated-references.json',dict(reason='Symbols without local declaration location',nodes=unlocated))
 stamp=datetime.now(timezone.utc).isoformat();dump('input-evidence.json',dict(head=head,working_tree=True,captured_at=stamp,inputs=hashes,exclusions=EXCLUDED,excluded_directories=['src/graphify-out','DB/Board/*/evidence','**/bin','**/obj'],policy='No game/API execution; navigation is not acceptance'));dump('source-manifest.json',dict(algorithm='sha256',files=hashes,excluded=EXCLUDED))
 # Only AST inputs receive native Graphify stamps. Selective documents remain
 # unstamped for semantic updates, rather than pretending full semantic coverage.
 dump('manifest.json',{})
 save_manifest({'code':[str(p) for p in code]},manifest_path=str(O/'manifest.json'),kind='ast',root=R,scan_corpus=[str(p) for p in code],clear_semantic=[str(p) for p in code])
 dump('semantic-coverage.json',dict(mode='Fresh AST + Markdown structure + fresh reviewed project semantics',code_files=len(code),markdown_files=len(docs),doc_heading_occurrences=headings,resolved_markdown_links=links,curated_mechanisms=len(mechanisms)+len(fragment["nodes"]),curated_source_files=sorted(set(semantic_files)|set(fragment["input_sha256"])),host_semantic_chunks=fragment["chunks"],host_semantic_inputs=len(fragment["input_sha256"]),limitations=['Host semantic coverage is selective; exact current inputs are listed in curated_source_files','No image vision extraction','INFERRED architecture mappings are not runtime traces','Undirected graph collapses some relations; extraction.json retains them','Generated status and graph docs excluded to avoid circular hashes','Historical semantic fragments intentionally replaced'],token_usage=dict(input=None,output=None,status='unmeasured host-agent extraction')))
 counts=dict(nodes=G.number_of_nodes(),edges=G.number_of_edges(),communities=len(c),extraction_nodes=len(ns),extraction_edges=len(es),code_files=len(code),markdown_files=len(docs),pruned_unresolved_edges=len(pruned),canonical_selfloops_pruned=len(canonical_selfloops),unlocated_reference_nodes=len(unlocated));dump('counts.json',counts);dump('cost.json',dict(run=stamp,input_tokens=None,output_tokens=None,status='unmeasured',backend='Host-agent semantics; offline AST/Markdown'));(O/'.graphify_root').write_text(str(R),encoding='utf-8');(O/'.graphify_python').write_text(sys.executable,encoding='utf-8')
 # Hash only stable exports owned by this builder. Live logs and later quality/
 # publication receipts can change after verification, and must not form a cycle.
 export_names={'graph.json','graph.html','GRAPH_REPORT.md','extraction.json','.graphify_labels.json','community-cohesion.json','diagnostics.json','pruned-unresolved-edges.json','unlocated-references.json','input-evidence.json','source-manifest.json','manifest.json','semantic-coverage.json','counts.json','cost.json','.graphify_root','.graphify_python','ast-warnings.json'}
 v=dict(head=head,working_tree=True,input_hashes_verified=len(hashes),semantic_input_hashes_verified=len(fragment['input_sha256']),missing_source_files=0,out_of_range_locations=0,dangling_edges=0,self_loops=0,ast_warnings=ast_warnings,**counts);v['artifact_sha256']={name:sha(O/name) for name in sorted(export_names)};dump('verification.json',v);print(json.dumps(counts),flush=True)
if __name__=='__main__':main()
