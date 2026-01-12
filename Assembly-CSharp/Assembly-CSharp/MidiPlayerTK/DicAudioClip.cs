using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	// Token: 0x02000304 RID: 772
	public class DicAudioClip : global::Il2CppSystem.Object
	{
		// Token: 0x06008CE4 RID: 36068 RVA: 0x002E721C File Offset: 0x002E541C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325355, RefRangeEnd = 325357, XrefRangeStart = 325344, XrefRangeEnd = 325355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioClip.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008CE5 RID: 36069 RVA: 0x002E7250 File Offset: 0x002E5450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325370, RefRangeEnd = 325372, XrefRangeStart = 325357, XrefRangeEnd = 325370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Add(string name, AudioClip clip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioClip.NativeMethodInfoPtr_Add_Public_Static_Void_String_AudioClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008CE6 RID: 36070 RVA: 0x002E72B4 File Offset: 0x002E54B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325377, RefRangeEnd = 325378, XrefRangeStart = 325372, XrefRangeEnd = 325377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Exist(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioClip.NativeMethodInfoPtr_Exist_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CE7 RID: 36071 RVA: 0x002E730C File Offset: 0x002E550C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 325383, RefRangeEnd = 325385, XrefRangeStart = 325378, XrefRangeEnd = 325383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip Get(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioClip.NativeMethodInfoPtr_Get_Public_Static_AudioClip_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
			}
		}

		// Token: 0x06008CE8 RID: 36072 RVA: 0x002E736C File Offset: 0x002E556C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DicAudioClip()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DicAudioClip.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008CE9 RID: 36073 RVA: 0x002E73B8 File Offset: 0x002E55B8
		// Note: this type is marked as 'beforefieldinit'.
		static DicAudioClip()
		{
			Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "DicAudioClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr);
			DicAudioClip.NativeFieldInfoPtr_dicSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr, "dicSamples");
			DicAudioClip.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr, 100685334);
			DicAudioClip.NativeMethodInfoPtr_Add_Public_Static_Void_String_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr, 100685335);
			DicAudioClip.NativeMethodInfoPtr_Exist_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr, 100685336);
			DicAudioClip.NativeMethodInfoPtr_Get_Public_Static_AudioClip_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr, 100685337);
			DicAudioClip.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DicAudioClip>.NativeClassPtr, 100685338);
		}

		// Token: 0x06008CEA RID: 36074 RVA: 0x00003C40 File Offset: 0x00001E40
		public DicAudioClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001BF9 RID: 7161
		// (get) Token: 0x06008CEB RID: 36075 RVA: 0x002E7460 File Offset: 0x002E5660
		// (set) Token: 0x06008CEC RID: 36076 RVA: 0x002E748B File Offset: 0x002E568B
		public unsafe static Dictionary<string, AudioClip> dicSamples
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DicAudioClip.NativeFieldInfoPtr_dicSamples, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AudioClip>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DicAudioClip.NativeFieldInfoPtr_dicSamples, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040071B5 RID: 29109
		private static readonly IntPtr NativeFieldInfoPtr_dicSamples;

		// Token: 0x040071B6 RID: 29110
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x040071B7 RID: 29111
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Void_String_AudioClip_0;

		// Token: 0x040071B8 RID: 29112
		private static readonly IntPtr NativeMethodInfoPtr_Exist_Public_Static_Boolean_String_0;

		// Token: 0x040071B9 RID: 29113
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_AudioClip_String_0;

		// Token: 0x040071BA RID: 29114
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
