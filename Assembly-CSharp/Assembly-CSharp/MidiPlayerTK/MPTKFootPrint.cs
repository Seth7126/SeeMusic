using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	// Token: 0x02000005 RID: 5
	public class MPTKFootPrint : MonoBehaviour
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00005864 File Offset: 0x00003A64
		// (set) Token: 0x06000096 RID: 150 RVA: 0x000058B4 File Offset: 0x00003AB4
		public unsafe int SettingFirstNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_get_SettingFirstNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 2997, XrefRangeEnd = 2999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_set_SettingFirstNote_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00005908 File Offset: 0x00003B08
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00005958 File Offset: 0x00003B58
		public unsafe int SettingLastNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_get_SettingLastNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_set_SettingLastNote_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000059AC File Offset: 0x00003BAC
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000059FC File Offset: 0x00003BFC
		public unsafe uint SettingShiftLeft
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_get_SettingShiftLeft_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 2999, XrefRangeEnd = 3002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_set_SettingShiftLeft_Public_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00005A50 File Offset: 0x00003C50
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00005AA0 File Offset: 0x00003CA0
		public unsafe int SettingCountNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_get_SettingCountNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 3002, XrefRangeEnd = 3003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_set_SettingCountNote_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005AF4 File Offset: 0x00003CF4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 3029, RefRangeEnd = 3038, XrefRangeStart = 3003, XrefRangeEnd = 3029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Configuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_Configuration_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005B38 File Offset: 0x00003D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 3038, XrefRangeEnd = 3070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005B7C File Offset: 0x00003D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 3070, XrefRangeEnd = 3078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_MPTK_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005BC0 File Offset: 0x00003DC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 3089, RefRangeEnd = 3090, XrefRangeStart = 3078, XrefRangeEnd = 3089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddOne(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_MPTK_AddOne_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005C1C File Offset: 0x00003E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 3090, XrefRangeEnd = 3137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddMultiple(string filter = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_MPTK_AddMultiple_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005C78 File Offset: 0x00003E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 3137, XrefRangeEnd = 3171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MPTKFootPrint.FootPrint> MPTK_Search(List<MPTKEvent> sequence, int countnote = -1, float tempoScore = -1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sequence);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countnote;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tempoScore;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_MPTK_Search_Public_List_1_FootPrint_List_1_MPTKEvent_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKFootPrint.FootPrint>>(intPtr3) : null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005D0C File Offset: 0x00003F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 3171, XrefRangeEnd = 3195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<int> Decode(ulong footprint, int countNote)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref footprint;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countNote;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_Decode_Private_List_1_Int32_UInt64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr3) : null;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005D88 File Offset: 0x00003F88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 3254, RefRangeEnd = 3255, XrefRangeStart = 3195, XrefRangeEnd = 3254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKFootPrint.FootPrint MPTK_Encode(List<MPTKEvent> sequence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sequence);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr_MPTK_Encode_Public_FootPrint_List_1_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKFootPrint.FootPrint>(intPtr3) : null;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005DF8 File Offset: 0x00003FF8
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKFootPrint()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005E44 File Offset: 0x00004044
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKFootPrint()
		{
			Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKFootPrint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr);
			MPTKFootPrint.NativeFieldInfoPtr_MPTK_MidiLib = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "MPTK_MidiLib");
			MPTKFootPrint.NativeFieldInfoPtr_Verbose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "Verbose");
			MPTKFootPrint.NativeFieldInfoPtr_firstNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "firstNote");
			MPTKFootPrint.NativeFieldInfoPtr_lastNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "lastNote");
			MPTKFootPrint.NativeFieldInfoPtr_shiftLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "shiftLeft");
			MPTKFootPrint.NativeFieldInfoPtr_masque = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "masque");
			MPTKFootPrint.NativeFieldInfoPtr_countNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "countNote");
			MPTKFootPrint.NativeFieldInfoPtr_maxNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "maxNote");
			MPTKFootPrint.NativeFieldInfoPtr_midiFileLoader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "midiFileLoader");
			MPTKFootPrint.NativeMethodInfoPtr_get_SettingFirstNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663416);
			MPTKFootPrint.NativeMethodInfoPtr_set_SettingFirstNote_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663417);
			MPTKFootPrint.NativeMethodInfoPtr_get_SettingLastNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663418);
			MPTKFootPrint.NativeMethodInfoPtr_set_SettingLastNote_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663419);
			MPTKFootPrint.NativeMethodInfoPtr_get_SettingShiftLeft_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663420);
			MPTKFootPrint.NativeMethodInfoPtr_set_SettingShiftLeft_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663421);
			MPTKFootPrint.NativeMethodInfoPtr_get_SettingCountNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663422);
			MPTKFootPrint.NativeMethodInfoPtr_set_SettingCountNote_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663423);
			MPTKFootPrint.NativeMethodInfoPtr_Configuration_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663424);
			MPTKFootPrint.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663425);
			MPTKFootPrint.NativeMethodInfoPtr_MPTK_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663426);
			MPTKFootPrint.NativeMethodInfoPtr_MPTK_AddOne_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663427);
			MPTKFootPrint.NativeMethodInfoPtr_MPTK_AddMultiple_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663428);
			MPTKFootPrint.NativeMethodInfoPtr_MPTK_Search_Public_List_1_FootPrint_List_1_MPTKEvent_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663429);
			MPTKFootPrint.NativeMethodInfoPtr_Decode_Private_List_1_Int32_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663430);
			MPTKFootPrint.NativeMethodInfoPtr_MPTK_Encode_Public_FootPrint_List_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663431);
			MPTKFootPrint.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, 100663432);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000057FC File Offset: 0x000039FC
		public MPTKFootPrint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000607C File Offset: 0x0000427C
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x000060B0 File Offset: 0x000042B0
		public unsafe List<MPTKFootPrint.FootPrint> MPTK_MidiLib
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_MPTK_MidiLib);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKFootPrint.FootPrint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_MPTK_MidiLib), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000060D8 File Offset: 0x000042D8
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00006100 File Offset: 0x00004300
		public unsafe bool Verbose
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_Verbose);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_Verbose)) = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00006124 File Offset: 0x00004324
		// (set) Token: 0x060000AD RID: 173 RVA: 0x0000614C File Offset: 0x0000434C
		public unsafe int firstNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_firstNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_firstNote)) = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00006170 File Offset: 0x00004370
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00006198 File Offset: 0x00004398
		public unsafe int lastNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_lastNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_lastNote)) = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000061BC File Offset: 0x000043BC
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000061E4 File Offset: 0x000043E4
		public unsafe uint shiftLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_shiftLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_shiftLeft)) = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00006208 File Offset: 0x00004408
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00006230 File Offset: 0x00004430
		public unsafe ulong masque
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_masque);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_masque)) = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00006254 File Offset: 0x00004454
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000627C File Offset: 0x0000447C
		public unsafe int countNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_countNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_countNote)) = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000062A0 File Offset: 0x000044A0
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000062C8 File Offset: 0x000044C8
		public unsafe uint maxNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_maxNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_maxNote)) = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000062EC File Offset: 0x000044EC
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00006320 File Offset: 0x00004520
		public unsafe MidiFileLoader midiFileLoader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_midiFileLoader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFileLoader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.NativeFieldInfoPtr_midiFileLoader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiLib;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr_Verbose;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_firstNote;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_lastNote;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr_shiftLeft;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr_masque;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_countNote;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_maxNote;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_midiFileLoader;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_get_SettingFirstNote_Public_get_Int32_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_set_SettingFirstNote_Public_set_Void_Int32_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_get_SettingLastNote_Public_get_Int32_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_set_SettingLastNote_Public_set_Void_Int32_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_get_SettingShiftLeft_Public_get_UInt32_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_set_SettingShiftLeft_Public_set_Void_UInt32_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_get_SettingCountNote_Public_get_Int32_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_set_SettingCountNote_Public_set_Void_Int32_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_Configuration_Public_Void_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Clear_Public_Void_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddOne_Public_Void_String_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddMultiple_Public_Void_String_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Search_Public_List_1_FootPrint_List_1_MPTKEvent_Int32_Single_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Private_List_1_Int32_UInt64_Int32_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Encode_Public_FootPrint_List_1_MPTKEvent_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000006 RID: 6
		public class FootPrint : global::Il2CppSystem.Object
		{
			// Token: 0x1700001E RID: 30
			// (get) Token: 0x060000BA RID: 186 RVA: 0x00006348 File Offset: 0x00004548
			public unsafe int NoteCount
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 2945, XrefRangeEnd = 2946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.FootPrint.NativeMethodInfoPtr_get_NoteCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000BB RID: 187 RVA: 0x00006398 File Offset: 0x00004598
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 2946, XrefRangeEnd = 2959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FootPrint()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.FootPrint.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000BC RID: 188 RVA: 0x000063E4 File Offset: 0x000045E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 2959, XrefRangeEnd = 2997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MPTKFootPrint.FootPrint.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060000BD RID: 189 RVA: 0x0000643C File Offset: 0x0000463C
			// Note: this type is marked as 'beforefieldinit'.
			static FootPrint()
			{
				Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "FootPrint");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr);
				MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr, "Name");
				MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Ident = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr, "Ident");
				MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Notes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr, "Notes");
				MPTKFootPrint.FootPrint.NativeFieldInfoPtr_ScoreTempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr, "ScoreTempo");
				MPTKFootPrint.FootPrint.NativeMethodInfoPtr_get_NoteCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr, 100663433);
				MPTKFootPrint.FootPrint.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr, 100663434);
				MPTKFootPrint.FootPrint.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint.FootPrint>.NativeClassPtr, 100663435);
			}

			// Token: 0x060000BE RID: 190 RVA: 0x00003C40 File Offset: 0x00001E40
			public FootPrint(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060000BF RID: 191 RVA: 0x000064F4 File Offset: 0x000046F4
			// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000651D File Offset: 0x0000471D
			public unsafe string Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060000C1 RID: 193 RVA: 0x00006544 File Offset: 0x00004744
			// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000656C File Offset: 0x0000476C
			public unsafe ulong Ident
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Ident);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Ident)) = value;
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x00006590 File Offset: 0x00004790
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x000065C4 File Offset: 0x000047C4
			public unsafe List<MPTKEvent> Notes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Notes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_Notes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x000065EC File Offset: 0x000047EC
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x00006614 File Offset: 0x00004814
			public unsafe float ScoreTempo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_ScoreTempo);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKFootPrint.FootPrint.NativeFieldInfoPtr_ScoreTempo)) = value;
				}
			}

			// Token: 0x0400009D RID: 157
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x0400009E RID: 158
			private static readonly IntPtr NativeFieldInfoPtr_Ident;

			// Token: 0x0400009F RID: 159
			private static readonly IntPtr NativeFieldInfoPtr_Notes;

			// Token: 0x040000A0 RID: 160
			private static readonly IntPtr NativeFieldInfoPtr_ScoreTempo;

			// Token: 0x040000A1 RID: 161
			private static readonly IntPtr NativeMethodInfoPtr_get_NoteCount_Public_get_Int32_0;

			// Token: 0x040000A2 RID: 162
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000A3 RID: 163
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
		}

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("MidiPlayerTK.MPTKFootPrint/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060000C7 RID: 199 RVA: 0x00006638 File Offset: 0x00004838
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000C8 RID: 200 RVA: 0x00006684 File Offset: 0x00004884
			[CallerCount(0)]
			public unsafe ulong _MPTK_AddMultiple_b__25_0(MPTKFootPrint.FootPrint o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeMethodInfoPtr__MPTK_AddMultiple_b__25_0_Internal_UInt64_FootPrint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000C9 RID: 201 RVA: 0x000066EC File Offset: 0x000048EC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique()
			{
				Il2CppClassPointerStore<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MPTKFootPrint>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>.NativeClassPtr);
				MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>.NativeClassPtr, "<>9");
				MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>.NativeClassPtr, "<>9__25_0");
				MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>.NativeClassPtr, 100663437);
				MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeMethodInfoPtr__MPTK_AddMultiple_b__25_0_Internal_UInt64_FootPrint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>.NativeClassPtr, 100663438);
			}

			// Token: 0x060000CA RID: 202 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060000CB RID: 203 RVA: 0x00006768 File Offset: 0x00004968
			// (set) Token: 0x060000CC RID: 204 RVA: 0x00006793 File Offset: 0x00004993
			public unsafe static MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x060000CD RID: 205 RVA: 0x000067A8 File Offset: 0x000049A8
			// (set) Token: 0x060000CE RID: 206 RVA: 0x000067D3 File Offset: 0x000049D3
			public unsafe static Func<MPTKFootPrint.FootPrint, ulong> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MPTKFootPrint.FootPrint, ulong>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MPTKFootPrint.ObjectCompilerGeneratedNPrivateSealedObFu2FoUIUnique.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000A4 RID: 164
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040000A5 RID: 165
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_AddMultiple_b__25_0_Internal_UInt64_FootPrint_0;
		}
	}
}
