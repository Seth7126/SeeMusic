using System;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Networking.Match
{
	// Token: 0x02000095 RID: 149
	public class CreateMatchRequest : Request
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000228 RID: 552 RVA: 0x00002050 File Offset: 0x00000250
		public string name
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000229 RID: 553 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600022A RID: 554 RVA: 0x00002050 File Offset: 0x00000250
		public uint size
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600022B RID: 555 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600022C RID: 556 RVA: 0x00002050 File Offset: 0x00000250
		public string publicAddress
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600022E RID: 558 RVA: 0x00002050 File Offset: 0x00000250
		public string privateAddress
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000230 RID: 560 RVA: 0x00002050 File Offset: 0x00000250
		public int eloScore
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000232 RID: 562 RVA: 0x00002050 File Offset: 0x00000250
		public bool advertise
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000234 RID: 564 RVA: 0x00002050 File Offset: 0x00000250
		public string password
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00002050 File Offset: 0x00000250
		public Dictionary<string, long> matchAttributes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000039F8 File Offset: 0x00001BF8
		public override string ToString()
		{
			/*
An exception occurred when decompiling this method (06000237)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.String UnityEngine.Networking.Match.CreateMatchRequest::ToString()

 ---> System.Exception: Inconsistent stack size at IL_008D
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 463
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 278
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 117
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00003AA4 File Offset: 0x00001CA4
		public override bool IsValid()
		{
			return base.IsValid() && this.size >= 2U && (this.matchAttributes == null || this.matchAttributes.Count <= 10);
		}
	}
}
