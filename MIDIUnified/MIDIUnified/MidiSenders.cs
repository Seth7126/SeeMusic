using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000088 RID: 136
	public static class MidiSenders : Object
	{
		// Token: 0x06000C58 RID: 3160 RVA: 0x00036F94 File Offset: 0x00035194
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 950057, RefRangeEnd = 950059, XrefRangeStart = 950034, XrefRangeEnd = 950057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(this IMidiSender i, bool ignoreNullOrEmptyId = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNullOrEmptyId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenders.NativeMethodInfoPtr_Register_Public_Static_Void_IMidiSender_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00036FF4 File Offset: 0x000351F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950059, XrefRangeEnd = 950078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMidiSender GetById(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenders.NativeMethodInfoPtr_GetById_Public_Static_IMidiSender_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiSender>(intPtr3) : null;
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00037054 File Offset: 0x00035254
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 950091, RefRangeEnd = 950094, XrefRangeStart = 950078, XrefRangeEnd = 950091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unregister(this IMidiSender i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenders.NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiSender_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x000370A0 File Offset: 0x000352A0
		// Note: this type is marked as 'beforefieldinit'.
		static MidiSenders()
		{
			Il2CppClassPointerStore<MidiSenders>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "MidiSenders");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSenders>.NativeClassPtr);
			MidiSenders.NativeFieldInfoPtr_Senders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSenders>.NativeClassPtr, "Senders");
			MidiSenders.NativeMethodInfoPtr_Register_Public_Static_Void_IMidiSender_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenders>.NativeClassPtr, 100664507);
			MidiSenders.NativeMethodInfoPtr_GetById_Public_Static_IMidiSender_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenders>.NativeClassPtr, 100664508);
			MidiSenders.NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenders>.NativeClassPtr, 100664509);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiSenders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x00037120 File Offset: 0x00035320
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x0003714B File Offset: 0x0003534B
		public unsafe static List<IMidiSender> Senders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSenders.NativeFieldInfoPtr_Senders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IMidiSender>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSenders.NativeFieldInfoPtr_Senders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeFieldInfoPtr_Senders;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Static_Void_IMidiSender_Boolean_0;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr_GetById_Public_Static_IMidiSender_String_0;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Static_Void_IMidiSender_0;

		// Token: 0x02000089 RID: 137
		[ObfuscatedName("ForieroEngine.MIDIUnified.MidiSenders/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStidUnique : Object
		{
			// Token: 0x06000C5F RID: 3167 RVA: 0x00037160 File Offset: 0x00035360
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStidUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C60 RID: 3168 RVA: 0x000371AC File Offset: 0x000353AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950033, XrefRangeEnd = 950034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetById_b__0(IMidiSender i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C61 RID: 3169 RVA: 0x00037214 File Offset: 0x00035414
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStidUnique()
			{
				Il2CppClassPointerStore<MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSenders>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr);
				MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, "id");
				MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100664511);
				MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100664512);
			}

			// Token: 0x06000C62 RID: 3170 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedStidUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0003727C File Offset: 0x0003547C
			// (set) Token: 0x06000C64 RID: 3172 RVA: 0x000372A5 File Offset: 0x000354A5
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400084F RID: 2127
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04000850 RID: 2128
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000851 RID: 2129
			private static readonly IntPtr NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_IMidiSender_0;
		}
	}
}
