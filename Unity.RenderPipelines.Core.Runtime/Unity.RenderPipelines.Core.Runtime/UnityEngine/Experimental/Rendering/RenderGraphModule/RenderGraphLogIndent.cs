using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000054 RID: 84
	public sealed class RenderGraphLogIndent : ValueType
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x00016F88 File Offset: 0x00015188
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 926016, RefRangeEnd = 926019, XrefRangeStart = 926012, XrefRangeEnd = 926016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphLogIndent(RenderGraphLogger logger, int indentation = 1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indentation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogIndent.NativeMethodInfoPtr__ctor_Public_Void_RenderGraphLogger_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00017004 File Offset: 0x00015204
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 926023, RefRangeEnd = 926029, XrefRangeStart = 926019, XrefRangeEnd = 926023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogIndent.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001704C File Offset: 0x0001524C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926029, XrefRangeEnd = 926033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogIndent.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000170A8 File Offset: 0x000152A8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphLogIndent()
		{
			Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphLogIndent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr);
			RenderGraphLogIndent.NativeFieldInfoPtr_m_Indentation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr, "m_Indentation");
			RenderGraphLogIndent.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr, "m_Logger");
			RenderGraphLogIndent.NativeFieldInfoPtr_m_Disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr, "m_Disposed");
			RenderGraphLogIndent.NativeMethodInfoPtr__ctor_Public_Void_RenderGraphLogger_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr, 100663716);
			RenderGraphLogIndent.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr, 100663717);
			RenderGraphLogIndent.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr, 100663718);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0000415B File Offset: 0x0000235B
		public RenderGraphLogIndent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00017150 File Offset: 0x00015350
		public RenderGraphLogIndent()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphLogIndent>.NativeClassPtr))
		{
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00017164 File Offset: 0x00015364
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0001718C File Offset: 0x0001538C
		public unsafe int m_Indentation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogIndent.NativeFieldInfoPtr_m_Indentation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogIndent.NativeFieldInfoPtr_m_Indentation)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x000171B0 File Offset: 0x000153B0
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x000171E4 File Offset: 0x000153E4
		public unsafe RenderGraphLogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogIndent.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphLogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogIndent.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0001720C File Offset: 0x0001540C
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00017234 File Offset: 0x00015434
		public unsafe bool m_Disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogIndent.NativeFieldInfoPtr_m_Disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogIndent.NativeFieldInfoPtr_m_Disposed)) = value;
			}
		}

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeFieldInfoPtr_m_Indentation;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeFieldInfoPtr_m_Disposed;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderGraphLogger_Int32_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;
	}
}
