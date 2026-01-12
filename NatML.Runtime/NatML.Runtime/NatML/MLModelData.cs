using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using NatML.API.Types;
using UnityEngine;

namespace NatML
{
	// Token: 0x02000019 RID: 25
	public sealed class MLModelData : ScriptableObject
	{
		// Token: 0x0600010F RID: 271 RVA: 0x000066A8 File Offset: 0x000048A8
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLModelData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLModelData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLModelData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000066F4 File Offset: 0x000048F4
		// Note: this type is marked as 'beforefieldinit'.
		static MLModelData()
		{
			Il2CppClassPointerStore<MLModelData>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLModelData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLModelData>.NativeClassPtr);
			MLModelData.NativeFieldInfoPtr_session = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLModelData>.NativeClassPtr, "session");
			MLModelData.NativeFieldInfoPtr_graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLModelData>.NativeClassPtr, "graph");
			MLModelData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLModelData>.NativeClassPtr, 100663379);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006760 File Offset: 0x00004960
		public MLModelData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000112 RID: 274 RVA: 0x0000676C File Offset: 0x0000496C
		// (set) Token: 0x06000113 RID: 275 RVA: 0x000067A0 File Offset: 0x000049A0
		public unsafe PredictorSession session
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModelData.NativeFieldInfoPtr_session);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModelData.NativeFieldInfoPtr_session), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000114 RID: 276 RVA: 0x000067C8 File Offset: 0x000049C8
		// (set) Token: 0x06000115 RID: 277 RVA: 0x000067FC File Offset: 0x000049FC
		public unsafe Il2CppStructArray<byte> graph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModelData.NativeFieldInfoPtr_graph);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLModelData.NativeFieldInfoPtr_graph), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr_session;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr_graph;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
