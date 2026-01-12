using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000084 RID: 132
	public static class MidiReceivers : Object
	{
		// Token: 0x06000C3D RID: 3133 RVA: 0x00036800 File Offset: 0x00034A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949945, XrefRangeEnd = 949968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(this IMidiReceiver i, bool ignoreNullOrEmptyId = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNullOrEmptyId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiReceivers.NativeMethodInfoPtr_Register_Public_Static_Void_IMidiReceiver_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00036860 File Offset: 0x00034A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949968, XrefRangeEnd = 949987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMidiReceiver GetById(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiReceivers.NativeMethodInfoPtr_GetById_Public_Static_IMidiReceiver_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiReceiver>(intPtr3) : null;
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x000368C0 File Offset: 0x00034AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949987, XrefRangeEnd = 950000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unregister(this IMidiReceiver i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiReceivers.NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiReceiver_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0003690C File Offset: 0x00034B0C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiReceivers()
		{
			Il2CppClassPointerStore<MidiReceivers>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "MidiReceivers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiReceivers>.NativeClassPtr);
			MidiReceivers.NativeFieldInfoPtr_Receivers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiReceivers>.NativeClassPtr, "Receivers");
			MidiReceivers.NativeMethodInfoPtr_Register_Public_Static_Void_IMidiReceiver_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiReceivers>.NativeClassPtr, 100664494);
			MidiReceivers.NativeMethodInfoPtr_GetById_Public_Static_IMidiReceiver_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiReceivers>.NativeClassPtr, 100664495);
			MidiReceivers.NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiReceiver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiReceivers>.NativeClassPtr, 100664496);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiReceivers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x0003698C File Offset: 0x00034B8C
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x000369B7 File Offset: 0x00034BB7
		public unsafe static List<IMidiReceiver> Receivers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiReceivers.NativeFieldInfoPtr_Receivers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IMidiReceiver>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiReceivers.NativeFieldInfoPtr_Receivers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeFieldInfoPtr_Receivers;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Static_Void_IMidiReceiver_Boolean_0;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeMethodInfoPtr_GetById_Public_Static_IMidiReceiver_String_0;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiReceiver_0;

		// Token: 0x02000085 RID: 133
		[ObfuscatedName("ForieroEngine.MIDIUnified.MidiReceivers/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStidUnique : Object
		{
			// Token: 0x06000C44 RID: 3140 RVA: 0x000369CC File Offset: 0x00034BCC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStidUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C45 RID: 3141 RVA: 0x00036A18 File Offset: 0x00034C18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949944, XrefRangeEnd = 949945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetById_b__0(IMidiReceiver i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiReceiver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C46 RID: 3142 RVA: 0x00036A80 File Offset: 0x00034C80
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStidUnique()
			{
				Il2CppClassPointerStore<MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiReceivers>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr);
				MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, "id");
				MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100664498);
				MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiReceiver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100664499);
			}

			// Token: 0x06000C47 RID: 3143 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedStidUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00036AE8 File Offset: 0x00034CE8
			// (set) Token: 0x06000C49 RID: 3145 RVA: 0x00036B11 File Offset: 0x00034D11
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiReceivers.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000841 RID: 2113
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04000842 RID: 2114
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000843 RID: 2115
			private static readonly IntPtr NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiReceiver_0;
		}
	}
}
