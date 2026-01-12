using System;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Networking.Match
{
	// Token: 0x0200009C RID: 156
	public class ListMatchRequest : Request
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00002050 File Offset: 0x00000250
		public int pageSize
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00002050 File Offset: 0x00000250
		public int pageNum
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00002050 File Offset: 0x00000250
		public string nameFilter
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00002050 File Offset: 0x00000250
		public bool filterOutPrivateMatches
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00002050 File Offset: 0x00000250
		public Dictionary<string, long> matchAttributeFilterLessThan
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00002050 File Offset: 0x00000250
		public Dictionary<string, long> matchAttributeFilterEqualTo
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		public Dictionary<string, long> matchAttributeFilterGreaterThan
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

		// Token: 0x06000262 RID: 610 RVA: 0x00003C90 File Offset: 0x00001E90
		public override string ToString()
		{
			/*
An exception occurred when decompiling this method (06000262)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.String UnityEngine.Networking.Match.ListMatchRequest::ToString()

 ---> System.Exception: Inconsistent stack size at IL_00A9
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 463
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 278
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 117
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00003D58 File Offset: 0x00001F58
		public override bool IsValid()
		{
			int num = ((this.matchAttributeFilterLessThan == null) ? 0 : this.matchAttributeFilterLessThan.Count);
			num += ((this.matchAttributeFilterEqualTo == null) ? 0 : this.matchAttributeFilterEqualTo.Count);
			num += ((this.matchAttributeFilterGreaterThan == null) ? 0 : this.matchAttributeFilterGreaterThan.Count);
			return base.IsValid() && this.pageSize >= 1 && this.pageSize <= 1000 && num <= 10;
		}
	}
}
