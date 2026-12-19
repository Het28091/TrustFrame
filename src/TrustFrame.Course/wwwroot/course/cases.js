// Review training uses fictional changes and explicit acceptance criteria.
export const review = [
 {title:'Payroll export', file:'Payroll/Export.cs', goal:'Only finance reviewers may export a finalized payroll. Keep an audit reference without recording compensation.',
 lines:['  var run = await LoadRun(id);','+ if (!user.IsSignedIn) return Denied();','+ if (!run.Finalized) return Pending();','+ audit.Write(run.TotalSalary);','+ return Export(run);'],
 select:[1,3], prompt:'Which revision would you request?',
 options:['Keep the existing sign-in check and suppress every audit event','Require the finance policy and log only a trace reference','Permit every employee to export finalized runs'],answer:1,
 why:'A signed-in employee may lack finance permissions. A trace reference preserves accountability without storing compensation.',
 patch:'if (!CanReviewPayroll(user, run)) return Denied();\nif (!run.Finalized) return Pending();\naudit.Write(traceId);\nreturn Export(run);'},
 {title:'Release approval', file:'Delivery/Publish.cs',goal:'Only publish reviewed builds from the approved pipeline. Stop when approval is unavailable.',
 lines:['  var release = LoadBuild(id);','+ VerifyBuilderOrThrow(release);','+ var approved = ReadApproval(release) ?? true;','+ if (!approved) return Hold();','+ return Publish(release);'],
 select:[2],prompt:'How should a missing decision be handled?',
 options:['Hold until an explicit approval arrives','Use the previous release decision','Trust the filename'],answer:0,
 why:'The builder and approval are independent requirements. A missing decision cannot authorize release.',
 patch:'VerifyBuilderOrThrow(release);\nif (ReadApproval(release) != true) return Hold();\nreturn Publish(release);'},
 {title:'Support notifications',file:'Support/Notify.cs',goal:'Contact only opted-in customers. Keep the ticket contents out of operational logs.',
 lines:['  var ticket = FindTicket(id);','+ log.Write(ticket.Description);','+ if (ticket.Closed) return;','+ SendUpdate(ticket.Customer);'],
 select:[1,3],prompt:'Which change preserves the business workflow?',
 options:['Stop all notifications','Send first and check consent later','Log the ticket reference and check consent before sending'],answer:2,
 why:'Closure and notification consent are different conditions. Ticket descriptions may contain personal information.',
 patch:'log.Write(ticket.Reference);\nif (ticket.Closed || !ticket.Customer.OptedIn) return;\nSendUpdate(ticket.Customer);'}
];
export const fix = [
 {title:'Approve a refund',vars:['isManager','hasReceipt','alreadyPaid'],start:'isManager',goal:'Allow a refund only when a manager approves it, a receipt exists and the refund has not already been paid.', expected:(a,b,c)=>a&&b&&!c, hint:'Try a manager with no receipt, then try an already-paid refund.'},
 {title:'Publish a build',vars:['approved','trustedBuilder','revoked'],start:'approved || trustedBuilder',goal:'Require approval and a trusted builder. A revoked release must always be blocked.',expected:(a,b,c)=>a&&b&&!c,hint:'Revocation overrides every other decision.'},
 {title:'Read a record',vars:['isOwner','assignedReviewer','archived'],start:'isOwner',goal:'Allow an owner or assigned reviewer to read an active record. Archived records are unavailable to both.',expected:(a,b,c)=>(a||b)&&!c,hint:'Group the two permitted roles before checking the archive condition.'},
 {title:'Route a safety alert',vars:['critical','repeated','acknowledged'],start:'critical && repeated',goal:'Route every critical event immediately. Also route a repeated event if it remains unacknowledged.',expected:(a,b,c)=>a||(b&&!c),hint:'A critical event must still route when acknowledged.'}
];
export const incident = [
 {title:'Payroll queue',goal:'A payroll team reports a delayed export. Use only the fictional evidence below. Times are UTC.',
 evidence:['09:00  changes   policy service restart begins','09:02  trace P7  policy lookup timed out','09:02  trace P7  export held · 503 · bytes written 0','09:04  monitor   queue delay above threshold','09:06  changes   policy service healthy'],
 steps:[
 ['Which explanation best fits the timeline?',['Confirmed disclosure of all payroll records','A policy outage delayed processing','A failed password reset'],1,'P7 connects the timeout to the held export. The evidence does not establish disclosure.'],
 ['What should the responder do first?',['Preserve the trace and verify pending jobs remain held','Delete the queue','Disable approval checks'],0,'Preserve evidence and maintain the authorization boundary while confirming scope.'],
 ['What is sufficient to resume this job?',['A healthy status page alone','A verbal request','Recheck permission and confirm no duplicate output before retrying'],2,'Recovery requires a fresh decision and a safe retry. Document the delay and verify the final output.']]},
 {title:'Silent notifications',goal:'Operations expected a page for repeated delivery failures. Determine where the notification path stopped.',
 evidence:['13:01  release   pager destination changed','13:03  delivery  25 failures in 60 seconds','13:04  monitor   threshold 20 exceeded · alert N4','13:04  router    N4 destination missing · queued','13:12  on-call   no acknowledgment recorded'],
 steps:[
 ['Which record best explains the missed page?',['Release time alone','Delivery count alone','N4 destination missing'],2,'The alert was created. Its routing record identifies where delivery failed.'],
 ['How should the team restore coverage?',['Increase the threshold','Use the approved backup route and notify on-call','Clear all queued alerts'],1,'Restore coverage while preserving the original queue and routing history.'],
 ['What would demonstrate recovery?',['A labeled test alert reaches the intended responder and is acknowledged','A green build','The router process starts'],0,'Test the entire path and add a release check for missing destinations.']]}
];
export const sdlc = [
 ['Requirements','A clinic wants to share appointment summaries. What acceptance criterion can a tester verify?',['Use modern security','Only assigned clinicians can open a summary and every decision generates an audit reference','Make the screen fast'],1,'Write explicit allowed and denied cases, including the expected audit event.'],
 ['Design','A web portal asks a records service for a summary. Where should the design document place a trust boundary?',['At the call into the records service, where identity and assignment must be checked','At a button color change','Only at application startup'],0,'Diagram the identity, resource and decision at each service boundary.'],
 ['Implementation','How should exports and previews enforce the same rule?',['Maintain two unrelated rules','Hide the export button','Call one tested authorization policy on both server paths'],2,'Shared policy reduces drift. Both operations must invoke it.'],
 ['Verification','Which test most directly checks reassignment?',['Check that the page loads','Move a case to a new clinician and assert both the former denial and new approval','Check only the administrator view'],1,'Verify both allowed and denied behavior after a state change.'],
 ['Release','Which evidence supports deploying this change?',['Reviewed policy tests, an approved artifact and a rehearsed rollback','An informal message','A filename containing final'],0,'Tie the reviewed build to the deployed artifact and retain a recovery route.'],
 ['Operations','How should the team measure whether denial alerts work?',['Log patient names','Count deployments','Confirm a synthetic denial reaches the responder without patient data'],2,'Exercise detection and delivery together without retaining clinical details.'],
 ['Maintenance','The clinic adds temporary coverage. What should change?',['Make temporary access permanent','Document expiration, update the policy and test access after expiry','Rely on calendar reminders'],1,'Turn changes in clinical responsibility into explicit, time-bound rules and regression tests.']
].map(step=>({title:step[0],goal:'Follow a clinic’s appointment summary feature from requirements through maintenance.',steps:[step.slice(1)]}));
export const groups={review,fix,incident,sdlc};
