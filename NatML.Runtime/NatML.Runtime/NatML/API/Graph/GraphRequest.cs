using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace NatML.API.Graph
{
	// Token: 0x0200006D RID: 109
	public sealed class GraphRequest : Object
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x00017D7C File Offset: 0x00015F7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1123632, RefRangeEnd = 1123634, XrefRangeStart = 1123628, XrefRangeEnd = 1123632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphRequest()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphRequest.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00017DC8 File Offset: 0x00015FC8
		// Note: this type is marked as 'beforefieldinit'.
		static GraphRequest()
		{
			Il2CppClassPointerStore<GraphRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Graph", "GraphRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr);
			GraphRequest.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr, "query");
			GraphRequest.NativeFieldInfoPtr_variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr, "variables");
			GraphRequest.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr, 100663687);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00002833 File Offset: 0x00000A33
		public GraphRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00017E34 File Offset: 0x00016034
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00017E5D File Offset: 0x0001605D
		public unsafe string query
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphRequest.NativeFieldInfoPtr_query);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphRequest.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00017E84 File Offset: 0x00016084
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00017EB8 File Offset: 0x000160B8
		public unsafe Dictionary<string, Object> variables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphRequest.NativeFieldInfoPtr_variables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphRequest.NativeFieldInfoPtr_variables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeFieldInfoPtr_query;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeFieldInfoPtr_variables;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
