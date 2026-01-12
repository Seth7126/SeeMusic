using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using MS.Internal.Xml.XPath;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200014F RID: 335
	public class DoubleLinkAxis : Axis
	{
		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x0009376C File Offset: 0x0009196C
		// (set) Token: 0x06001A92 RID: 6802 RVA: 0x000937C4 File Offset: 0x000919C4
		public unsafe Axis Next
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DoubleLinkAxis.NativeMethodInfoPtr_get_Next_Internal_get_Axis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Axis>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DoubleLinkAxis.NativeMethodInfoPtr_set_Next_Internal_set_Void_Axis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x00093820 File Offset: 0x00091A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 522102, XrefRangeEnd = 522106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DoubleLinkAxis(Axis axis, DoubleLinkAxis inputaxis)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(axis);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inputaxis);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DoubleLinkAxis.NativeMethodInfoPtr__ctor_Internal_Void_Axis_DoubleLinkAxis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0009389C File Offset: 0x00091A9C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 522116, RefRangeEnd = 522121, XrefRangeStart = 522106, XrefRangeEnd = 522116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DoubleLinkAxis ConvertTree(Axis axis)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(axis);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DoubleLinkAxis.NativeMethodInfoPtr_ConvertTree_Internal_Static_DoubleLinkAxis_Axis_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DoubleLinkAxis>(intPtr3) : null;
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000938FC File Offset: 0x00091AFC
		// Note: this type is marked as 'beforefieldinit'.
		static DoubleLinkAxis()
		{
			Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "DoubleLinkAxis");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr);
			DoubleLinkAxis.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr, "next");
			DoubleLinkAxis.NativeMethodInfoPtr_get_Next_Internal_get_Axis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr, 100667022);
			DoubleLinkAxis.NativeMethodInfoPtr_set_Next_Internal_set_Void_Axis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr, 100667023);
			DoubleLinkAxis.NativeMethodInfoPtr__ctor_Internal_Void_Axis_DoubleLinkAxis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr, 100667024);
			DoubleLinkAxis.NativeMethodInfoPtr_ConvertTree_Internal_Static_DoubleLinkAxis_Axis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoubleLinkAxis>.NativeClassPtr, 100667025);
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x00093990 File Offset: 0x00091B90
		public DoubleLinkAxis(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x0009399C File Offset: 0x00091B9C
		// (set) Token: 0x06001A98 RID: 6808 RVA: 0x000939D0 File Offset: 0x00091BD0
		public unsafe Axis next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DoubleLinkAxis.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Axis>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DoubleLinkAxis.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400158F RID: 5519
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001590 RID: 5520
		private static readonly IntPtr NativeMethodInfoPtr_get_Next_Internal_get_Axis_0;

		// Token: 0x04001591 RID: 5521
		private static readonly IntPtr NativeMethodInfoPtr_set_Next_Internal_set_Void_Axis_0;

		// Token: 0x04001592 RID: 5522
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Axis_DoubleLinkAxis_0;

		// Token: 0x04001593 RID: 5523
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTree_Internal_Static_DoubleLinkAxis_Axis_0;
	}
}
