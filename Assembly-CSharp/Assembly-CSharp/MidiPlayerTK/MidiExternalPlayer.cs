using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.Networking;

namespace MidiPlayerTK
{
	// Token: 0x020002BB RID: 699
	public class MidiExternalPlayer : MidiFilePlayer
	{
		// Token: 0x170018C6 RID: 6342
		// (get) Token: 0x06007DB5 RID: 32181 RVA: 0x0029C1B4 File Offset: 0x0029A3B4
		// (set) Token: 0x06007DB6 RID: 32182 RVA: 0x0029C200 File Offset: 0x0029A400
		public new unsafe string MPTK_MidiName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_get_MPTK_MidiName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291005, XrefRangeEnd = 291009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_set_MPTK_MidiName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06007DB7 RID: 32183 RVA: 0x0029C25C File Offset: 0x0029A45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291009, XrefRangeEnd = 291010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_Awake_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007DB8 RID: 32184 RVA: 0x0029C2A0 File Offset: 0x0029A4A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291010, XrefRangeEnd = 291039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_Start_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007DB9 RID: 32185 RVA: 0x0029C2E4 File Offset: 0x0029A4E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291039, XrefRangeEnd = 291090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MPTK_Play(bool alreadyLoaded = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alreadyLoaded;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Play_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007DBA RID: 32186 RVA: 0x0029C344 File Offset: 0x0029A544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291090, XrefRangeEnd = 291095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> TheadLoadDataAndPlay(bool alreadyLoaded = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alreadyLoaded;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_TheadLoadDataAndPlay_Private_IEnumerator_1_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06007DBB RID: 32187 RVA: 0x0029C3AC File Offset: 0x0029A5AC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe MidiLoad MPTK_Load()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Load_Public_MidiLoad_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiLoad>(intPtr3) : null;
		}

		// Token: 0x170018C7 RID: 6343
		// (get) Token: 0x06007DBC RID: 32188 RVA: 0x0029C404 File Offset: 0x0029A604
		// (set) Token: 0x06007DBD RID: 32189 RVA: 0x0029C454 File Offset: 0x0029A654
		public new unsafe int MPTK_MidiIndex
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291095, XrefRangeEnd = 291101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291101, XrefRangeEnd = 291107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06007DBE RID: 32190 RVA: 0x0029C4A8 File Offset: 0x0029A6A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291107, XrefRangeEnd = 291117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void MPTK_Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Next_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007DBF RID: 32191 RVA: 0x0029C4EC File Offset: 0x0029A6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291117, XrefRangeEnd = 291127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void MPTK_Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007DC0 RID: 32192 RVA: 0x0029C530 File Offset: 0x0029A730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291127, XrefRangeEnd = 291128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiExternalPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007DC1 RID: 32193 RVA: 0x0029C57C File Offset: 0x0029A77C
		[CallerCount(0)]
		public unsafe void _Start_b__5_0(string midiname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(midiname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr__Start_b__5_0_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007DC2 RID: 32194 RVA: 0x0029C5D8 File Offset: 0x0029A7D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291128, XrefRangeEnd = 291129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__0(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.NativeMethodInfoPtr___n__0_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007DC3 RID: 32195 RVA: 0x0029C634 File Offset: 0x0029A834
		// Note: this type is marked as 'beforefieldinit'.
		static MidiExternalPlayer()
		{
			Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiExternalPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr);
			MidiExternalPlayer.NativeFieldInfoPtr_pathmidiNameToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, "pathmidiNameToPlay");
			MidiExternalPlayer.NativeMethodInfoPtr_get_MPTK_MidiName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683139);
			MidiExternalPlayer.NativeMethodInfoPtr_set_MPTK_MidiName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683140);
			MidiExternalPlayer.NativeMethodInfoPtr_Awake_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683141);
			MidiExternalPlayer.NativeMethodInfoPtr_Start_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683142);
			MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Play_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683143);
			MidiExternalPlayer.NativeMethodInfoPtr_TheadLoadDataAndPlay_Private_IEnumerator_1_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683144);
			MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Load_Public_MidiLoad_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683145);
			MidiExternalPlayer.NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683146);
			MidiExternalPlayer.NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683147);
			MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Next_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683148);
			MidiExternalPlayer.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683149);
			MidiExternalPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683150);
			MidiExternalPlayer.NativeMethodInfoPtr__Start_b__5_0_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683151);
			MidiExternalPlayer.NativeMethodInfoPtr___n__0_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, 100683152);
		}

		// Token: 0x06007DC4 RID: 32196 RVA: 0x0029C790 File Offset: 0x0029A990
		public MidiExternalPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170018C5 RID: 6341
		// (get) Token: 0x06007DC5 RID: 32197 RVA: 0x0029C79C File Offset: 0x0029A99C
		// (set) Token: 0x06007DC6 RID: 32198 RVA: 0x0029C7C5 File Offset: 0x0029A9C5
		public unsafe string pathmidiNameToPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer.NativeFieldInfoPtr_pathmidiNameToPlay);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer.NativeFieldInfoPtr_pathmidiNameToPlay), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400659A RID: 26010
		private static readonly IntPtr NativeFieldInfoPtr_pathmidiNameToPlay;

		// Token: 0x0400659B RID: 26011
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiName_Public_get_String_0;

		// Token: 0x0400659C RID: 26012
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_MidiName_Public_set_Void_String_0;

		// Token: 0x0400659D RID: 26013
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Void_0;

		// Token: 0x0400659E RID: 26014
		private static readonly IntPtr NativeMethodInfoPtr_Start_Protected_Void_0;

		// Token: 0x0400659F RID: 26015
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Play_Public_Virtual_Void_Boolean_0;

		// Token: 0x040065A0 RID: 26016
		private static readonly IntPtr NativeMethodInfoPtr_TheadLoadDataAndPlay_Private_IEnumerator_1_Single_Boolean_0;

		// Token: 0x040065A1 RID: 26017
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_MidiLoad_0;

		// Token: 0x040065A2 RID: 26018
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0;

		// Token: 0x040065A3 RID: 26019
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0;

		// Token: 0x040065A4 RID: 26020
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Next_Public_Void_0;

		// Token: 0x040065A5 RID: 26021
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Previous_Public_Void_0;

		// Token: 0x040065A6 RID: 26022
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040065A7 RID: 26023
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__5_0_Private_Void_String_0;

		// Token: 0x040065A8 RID: 26024
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Void_String_0;

		// Token: 0x020002BC RID: 700
		[ObfuscatedName("MidiPlayerTK.MidiExternalPlayer/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique : Object
		{
			// Token: 0x06007DC7 RID: 32199 RVA: 0x0029C7EC File Offset: 0x0029A9EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06007DC8 RID: 32200 RVA: 0x0029C838 File Offset: 0x0029AA38
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Start_b__5_1(string midiname, EventEndMidiEnum reason)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(midiname);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeMethodInfoPtr__Start_b__5_1_Internal_Void_String_EventEndMidiEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06007DC9 RID: 32201 RVA: 0x0029C8A4 File Offset: 0x0029AAA4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique()
			{
				Il2CppClassPointerStore<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>.NativeClassPtr);
				MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>.NativeClassPtr, "<>9");
				MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>.NativeClassPtr, "<>9__5_1");
				MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>.NativeClassPtr, 100683154);
				MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeMethodInfoPtr__Start_b__5_1_Internal_Void_String_EventEndMidiEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>.NativeClassPtr, 100683155);
			}

			// Token: 0x06007DCA RID: 32202 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170018C8 RID: 6344
			// (get) Token: 0x06007DCB RID: 32203 RVA: 0x0029C920 File Offset: 0x0029AB20
			// (set) Token: 0x06007DCC RID: 32204 RVA: 0x0029C94B File Offset: 0x0029AB4B
			public unsafe static MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170018C9 RID: 6345
			// (get) Token: 0x06007DCD RID: 32205 RVA: 0x0029C960 File Offset: 0x0029AB60
			// (set) Token: 0x06007DCE RID: 32206 RVA: 0x0029C98B File Offset: 0x0029AB8B
			public unsafe static UnityAction<string, EventEndMidiEnum> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction<string, EventEndMidiEnum>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiExternalPlayer.ObjectCompilerGeneratedNPrivateSealedObUn2StEvUnique.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040065A9 RID: 26025
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040065AA RID: 26026
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x040065AB RID: 26027
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040065AC RID: 26028
			private static readonly IntPtr NativeMethodInfoPtr__Start_b__5_1_Internal_Void_String_EventEndMidiEnum_0;
		}

		// Token: 0x020002BD RID: 701
		[ObfuscatedName("MidiPlayerTK.MidiExternalPlayer/<TheadLoadDataAndPlay>d__7")]
		public sealed class _TheadLoadDataAndPlay_d__7 : Object
		{
			// Token: 0x06007DCF RID: 32207 RVA: 0x0029C9A0 File Offset: 0x0029ABA0
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TheadLoadDataAndPlay_d__7(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06007DD0 RID: 32208 RVA: 0x0029CA00 File Offset: 0x0029AC00
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 290938, RefRangeEnd = 290941, XrefRangeStart = 290931, XrefRangeEnd = 290938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06007DD1 RID: 32209 RVA: 0x0029CA44 File Offset: 0x0029AC44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 290941, XrefRangeEnd = 290993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06007DD2 RID: 32210 RVA: 0x0029CA94 File Offset: 0x0029AC94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 290993, XrefRangeEnd = 290996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170018CE RID: 6350
			// (get) Token: 0x06007DD3 RID: 32211 RVA: 0x0029CAD8 File Offset: 0x0029ACD8
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06007DD4 RID: 32212 RVA: 0x0029CB28 File Offset: 0x0029AD28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 290996, XrefRangeEnd = 291002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170018CF RID: 6351
			// (get) Token: 0x06007DD5 RID: 32213 RVA: 0x0029CB6C File Offset: 0x0029AD6C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291002, XrefRangeEnd = 291005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06007DD6 RID: 32214 RVA: 0x0029CBC4 File Offset: 0x0029ADC4
			// Note: this type is marked as 'beforefieldinit'.
			static _TheadLoadDataAndPlay_d__7()
			{
				Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiExternalPlayer>.NativeClassPtr, "<TheadLoadDataAndPlay>d__7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr);
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, "<>1__state");
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, "<>2__current");
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Public_MidiExternalPlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, "<>4__this");
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr__req_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, "<req>5__2");
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, 100683156);
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, 100683157);
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, 100683158);
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, 100683159);
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, 100683160);
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, 100683161);
				MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExternalPlayer._TheadLoadDataAndPlay_d__7>.NativeClassPtr, 100683162);
			}

			// Token: 0x06007DD7 RID: 32215 RVA: 0x00003C40 File Offset: 0x00001E40
			public _TheadLoadDataAndPlay_d__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170018CA RID: 6346
			// (get) Token: 0x06007DD8 RID: 32216 RVA: 0x0029CCCC File Offset: 0x0029AECC
			// (set) Token: 0x06007DD9 RID: 32217 RVA: 0x0029CCF4 File Offset: 0x0029AEF4
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170018CB RID: 6347
			// (get) Token: 0x06007DDA RID: 32218 RVA: 0x0029CD18 File Offset: 0x0029AF18
			// (set) Token: 0x06007DDB RID: 32219 RVA: 0x0029CD40 File Offset: 0x0029AF40
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x170018CC RID: 6348
			// (get) Token: 0x06007DDC RID: 32220 RVA: 0x0029CD64 File Offset: 0x0029AF64
			// (set) Token: 0x06007DDD RID: 32221 RVA: 0x0029CD98 File Offset: 0x0029AF98
			public unsafe MidiExternalPlayer field_Public_MidiExternalPlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Public_MidiExternalPlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiExternalPlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr_field_Public_MidiExternalPlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170018CD RID: 6349
			// (get) Token: 0x06007DDE RID: 32222 RVA: 0x0029CDC0 File Offset: 0x0029AFC0
			// (set) Token: 0x06007DDF RID: 32223 RVA: 0x0029CDF4 File Offset: 0x0029AFF4
			public unsafe UnityWebRequest _req_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr__req_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiExternalPlayer._TheadLoadDataAndPlay_d__7.NativeFieldInfoPtr__req_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040065AD RID: 26029
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040065AE RID: 26030
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x040065AF RID: 26031
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiExternalPlayer_0;

			// Token: 0x040065B0 RID: 26032
			private static readonly IntPtr NativeFieldInfoPtr__req_5__2;

			// Token: 0x040065B1 RID: 26033
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040065B2 RID: 26034
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040065B3 RID: 26035
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040065B4 RID: 26036
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040065B5 RID: 26037
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x040065B6 RID: 26038
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040065B7 RID: 26039
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
