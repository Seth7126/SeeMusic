using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x0200011C RID: 284
	public static class MidiControllers : Object
	{
		// Token: 0x06001280 RID: 4736 RVA: 0x00054860 File Offset: 0x00052A60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 956790, RefRangeEnd = 956791, XrefRangeStart = 956767, XrefRangeEnd = 956790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(this IMidiController i, bool ignoreNullOrEmptyId = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNullOrEmptyId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiControllers.NativeMethodInfoPtr_Register_Public_Static_Void_IMidiController_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x000548C0 File Offset: 0x00052AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956791, XrefRangeEnd = 956810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMidiController GetById(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiControllers.NativeMethodInfoPtr_GetById_Public_Static_IMidiController_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiController>(intPtr3) : null;
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00054920 File Offset: 0x00052B20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 956823, RefRangeEnd = 956824, XrefRangeStart = 956810, XrefRangeEnd = 956823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unregister(this IMidiController i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiControllers.NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0005496C File Offset: 0x00052B6C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiControllers()
		{
			Il2CppClassPointerStore<MidiControllers>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "MidiControllers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiControllers>.NativeClassPtr);
			MidiControllers.NativeFieldInfoPtr_Selected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiControllers>.NativeClassPtr, "Selected");
			MidiControllers.NativeFieldInfoPtr_Controllers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiControllers>.NativeClassPtr, "Controllers");
			MidiControllers.NativeMethodInfoPtr_Register_Public_Static_Void_IMidiController_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiControllers>.NativeClassPtr, 100665286);
			MidiControllers.NativeMethodInfoPtr_GetById_Public_Static_IMidiController_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiControllers>.NativeClassPtr, 100665287);
			MidiControllers.NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiControllers>.NativeClassPtr, 100665288);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiControllers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x00054A00 File Offset: 0x00052C00
		// (set) Token: 0x06001286 RID: 4742 RVA: 0x00054A2B File Offset: 0x00052C2B
		public unsafe static IMidiController Selected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiControllers.NativeFieldInfoPtr_Selected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiController>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiControllers.NativeFieldInfoPtr_Selected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x00054A40 File Offset: 0x00052C40
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x00054A6B File Offset: 0x00052C6B
		public unsafe static List<IMidiController> Controllers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiControllers.NativeFieldInfoPtr_Controllers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IMidiController>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiControllers.NativeFieldInfoPtr_Controllers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EC4 RID: 3780
		private static readonly IntPtr NativeFieldInfoPtr_Selected;

		// Token: 0x04000EC5 RID: 3781
		private static readonly IntPtr NativeFieldInfoPtr_Controllers;

		// Token: 0x04000EC6 RID: 3782
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Static_Void_IMidiController_Boolean_0;

		// Token: 0x04000EC7 RID: 3783
		private static readonly IntPtr NativeMethodInfoPtr_GetById_Public_Static_IMidiController_String_0;

		// Token: 0x04000EC8 RID: 3784
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiController_0;

		// Token: 0x0200011D RID: 285
		[ObfuscatedName("ForieroEngine.MIDIUnified.Interfaces.MidiControllers/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStidUnique : Object
		{
			// Token: 0x06001289 RID: 4745 RVA: 0x00054A80 File Offset: 0x00052C80
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStidUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600128A RID: 4746 RVA: 0x00054ACC File Offset: 0x00052CCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956766, XrefRangeEnd = 956767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetById_b__0(IMidiController i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600128B RID: 4747 RVA: 0x00054B34 File Offset: 0x00052D34
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStidUnique()
			{
				Il2CppClassPointerStore<MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiControllers>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr);
				MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, "id");
				MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100665290);
				MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100665291);
			}

			// Token: 0x0600128C RID: 4748 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedStidUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000595 RID: 1429
			// (get) Token: 0x0600128D RID: 4749 RVA: 0x00054B9C File Offset: 0x00052D9C
			// (set) Token: 0x0600128E RID: 4750 RVA: 0x00054BC5 File Offset: 0x00052DC5
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiControllers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000EC9 RID: 3785
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04000ECA RID: 3786
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000ECB RID: 3787
			private static readonly IntPtr NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiController_0;
		}
	}
}
