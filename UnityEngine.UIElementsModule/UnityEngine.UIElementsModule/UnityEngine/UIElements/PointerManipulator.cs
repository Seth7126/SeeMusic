using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000064 RID: 100
	public class PointerManipulator : MouseManipulator
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x00018440 File Offset: 0x00016640
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624804, RefRangeEnd = 624806, XrefRangeStart = 624777, XrefRangeEnd = 624804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanStartManipulation(IPointerEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerManipulator.NativeMethodInfoPtr_CanStartManipulation_Protected_Boolean_IPointerEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000184A8 File Offset: 0x000166A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624809, RefRangeEnd = 624810, XrefRangeStart = 624806, XrefRangeEnd = 624809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanStopManipulation(IPointerEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerManipulator.NativeMethodInfoPtr_CanStopManipulation_Protected_Boolean_IPointerEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00018510 File Offset: 0x00016710
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 623696, RefRangeEnd = 623700, XrefRangeStart = 623696, XrefRangeEnd = 623700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerManipulator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerManipulator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerManipulator.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001855C File Offset: 0x0001675C
		// Note: this type is marked as 'beforefieldinit'.
		static PointerManipulator()
		{
			Il2CppClassPointerStore<PointerManipulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerManipulator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerManipulator>.NativeClassPtr);
			PointerManipulator.NativeFieldInfoPtr_m_CurrentPointerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerManipulator>.NativeClassPtr, "m_CurrentPointerId");
			PointerManipulator.NativeMethodInfoPtr_CanStartManipulation_Protected_Boolean_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerManipulator>.NativeClassPtr, 100663854);
			PointerManipulator.NativeMethodInfoPtr_CanStopManipulation_Protected_Boolean_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerManipulator>.NativeClassPtr, 100663855);
			PointerManipulator.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerManipulator>.NativeClassPtr, 100663856);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000185DC File Offset: 0x000167DC
		public PointerManipulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x000185E8 File Offset: 0x000167E8
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00018610 File Offset: 0x00016810
		public unsafe int m_CurrentPointerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerManipulator.NativeFieldInfoPtr_m_CurrentPointerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerManipulator.NativeFieldInfoPtr_m_CurrentPointerId)) = value;
			}
		}

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentPointerId;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_CanStartManipulation_Protected_Boolean_IPointerEvent_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_CanStopManipulation_Protected_Boolean_IPointerEvent_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
