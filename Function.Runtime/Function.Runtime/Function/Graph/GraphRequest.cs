using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Function.Graph
{
	// Token: 0x02000050 RID: 80
	public sealed class GraphRequest : Object
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0000DAE8 File Offset: 0x0000BCE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1142938, RefRangeEnd = 1142940, XrefRangeStart = 1142934, XrefRangeEnd = 1142938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphRequest()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphRequest.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000DB34 File Offset: 0x0000BD34
		// Note: this type is marked as 'beforefieldinit'.
		static GraphRequest()
		{
			Il2CppClassPointerStore<GraphRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Graph", "GraphRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr);
			GraphRequest.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr, "query");
			GraphRequest.NativeFieldInfoPtr_variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr, "variables");
			GraphRequest.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphRequest>.NativeClassPtr, 100663434);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000025B8 File Offset: 0x000007B8
		public GraphRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000DBA0 File Offset: 0x0000BDA0
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0000DBC9 File Offset: 0x0000BDC9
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000DC24 File Offset: 0x0000BE24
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

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeFieldInfoPtr_query;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeFieldInfoPtr_variables;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
