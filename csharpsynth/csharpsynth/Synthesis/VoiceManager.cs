using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000018 RID: 24
	public class VoiceManager : Object
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x000060BC File Offset: 0x000042BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124444, RefRangeEnd = 1124445, XrefRangeStart = 1124394, XrefRangeEnd = 1124444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VoiceManager(int voiceCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref voiceCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000611C File Offset: 0x0000431C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124458, RefRangeEnd = 1124459, XrefRangeStart = 1124445, XrefRangeEnd = 1124458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Voice GetFreeVoice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_GetFreeVoice_Public_Voice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Voice>(intPtr3) : null;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006174 File Offset: 0x00004374
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124467, RefRangeEnd = 1124468, XrefRangeStart = 1124459, XrefRangeEnd = 1124467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToRegistry(Voice voice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_AddToRegistry_Public_Void_Voice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000061D0 File Offset: 0x000043D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124474, RefRangeEnd = 1124476, XrefRangeStart = 1124468, XrefRangeEnd = 1124474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromRegistry(int channel, int note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_RemoveFromRegistry_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006238 File Offset: 0x00004438
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1124481, RefRangeEnd = 1124490, XrefRangeStart = 1124476, XrefRangeEnd = 1124481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromRegistry(Voice voice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_RemoveFromRegistry_Public_Void_Voice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00006294 File Offset: 0x00004494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124490, XrefRangeEnd = 1124499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRegistry()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_ClearRegistry_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000062D8 File Offset: 0x000044D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1124518, RefRangeEnd = 1124521, XrefRangeStart = 1124499, XrefRangeEnd = 1124518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnloadPatches()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_UnloadPatches_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000631C File Offset: 0x0000451C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124521, XrefRangeEnd = 1124530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Voice StealOldest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_StealOldest_Private_Voice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Voice>(intPtr3) : null;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006374 File Offset: 0x00004574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124530, XrefRangeEnd = 1124539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Voice StealQuietestVoice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.NativeMethodInfoPtr_StealQuietestVoice_Private_Voice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Voice>(intPtr3) : null;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000063CC File Offset: 0x000045CC
		// Note: this type is marked as 'beforefieldinit'.
		static VoiceManager()
		{
			Il2CppClassPointerStore<VoiceManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "VoiceManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr);
			VoiceManager.NativeFieldInfoPtr_stealingMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "stealingMethod");
			VoiceManager.NativeFieldInfoPtr_polyphony = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "polyphony");
			VoiceManager.NativeFieldInfoPtr_freeVoices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "freeVoices");
			VoiceManager.NativeFieldInfoPtr_activeVoices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "activeVoices");
			VoiceManager.NativeFieldInfoPtr_registry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "registry");
			VoiceManager.NativeFieldInfoPtr_voicePool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "voicePool");
			VoiceManager.NativeFieldInfoPtr_vnodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "vnodes");
			VoiceManager.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663383);
			VoiceManager.NativeMethodInfoPtr_GetFreeVoice_Public_Voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663384);
			VoiceManager.NativeMethodInfoPtr_AddToRegistry_Public_Void_Voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663385);
			VoiceManager.NativeMethodInfoPtr_RemoveFromRegistry_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663386);
			VoiceManager.NativeMethodInfoPtr_RemoveFromRegistry_Public_Void_Voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663387);
			VoiceManager.NativeMethodInfoPtr_ClearRegistry_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663388);
			VoiceManager.NativeMethodInfoPtr_UnloadPatches_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663389);
			VoiceManager.NativeMethodInfoPtr_StealOldest_Private_Voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663390);
			VoiceManager.NativeMethodInfoPtr_StealQuietestVoice_Private_Voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, 100663391);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000245C File Offset: 0x0000065C
		public VoiceManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000653C File Offset: 0x0000473C
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00006564 File Offset: 0x00004764
		public unsafe VoiceStealEnum stealingMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_stealingMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_stealingMethod)) = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006588 File Offset: 0x00004788
		// (set) Token: 0x06000105 RID: 261 RVA: 0x000065B0 File Offset: 0x000047B0
		public unsafe int polyphony
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_polyphony);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_polyphony)) = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000065D4 File Offset: 0x000047D4
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00006608 File Offset: 0x00004808
		public unsafe LinkedList<Voice> freeVoices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_freeVoices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<Voice>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_freeVoices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00006630 File Offset: 0x00004830
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00006664 File Offset: 0x00004864
		public unsafe LinkedList<Voice> activeVoices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_activeVoices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<Voice>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_activeVoices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000668C File Offset: 0x0000488C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x000066C0 File Offset: 0x000048C0
		public unsafe Il2CppObjectBase registry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_registry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_registry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000066E8 File Offset: 0x000048E8
		// (set) Token: 0x0600010D RID: 269 RVA: 0x0000671C File Offset: 0x0000491C
		public unsafe Il2CppReferenceArray<Voice> voicePool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_voicePool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Voice>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_voicePool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00006744 File Offset: 0x00004944
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00006778 File Offset: 0x00004978
		public unsafe Stack<VoiceManager.VoiceNode> vnodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_vnodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<VoiceManager.VoiceNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.NativeFieldInfoPtr_vnodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr_stealingMethod;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr_polyphony;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr_freeVoices;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeFieldInfoPtr_activeVoices;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeFieldInfoPtr_registry;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr_voicePool;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr_vnodes;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_GetFreeVoice_Public_Voice_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_AddToRegistry_Public_Void_Voice_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromRegistry_Public_Void_Int32_Int32_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromRegistry_Public_Void_Voice_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_ClearRegistry_Public_Void_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_UnloadPatches_Public_Void_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_StealOldest_Private_Voice_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_StealQuietestVoice_Private_Voice_0;

		// Token: 0x02000019 RID: 25
		public class VoiceNode : Object
		{
			// Token: 0x06000110 RID: 272 RVA: 0x000067A0 File Offset: 0x000049A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VoiceNode()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VoiceManager.VoiceNode>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceManager.VoiceNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000111 RID: 273 RVA: 0x000067EC File Offset: 0x000049EC
			// Note: this type is marked as 'beforefieldinit'.
			static VoiceNode()
			{
				Il2CppClassPointerStore<VoiceManager.VoiceNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VoiceManager>.NativeClassPtr, "VoiceNode");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoiceManager.VoiceNode>.NativeClassPtr);
				VoiceManager.VoiceNode.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager.VoiceNode>.NativeClassPtr, "Value");
				VoiceManager.VoiceNode.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceManager.VoiceNode>.NativeClassPtr, "Next");
				VoiceManager.VoiceNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceManager.VoiceNode>.NativeClassPtr, 100663392);
			}

			// Token: 0x06000112 RID: 274 RVA: 0x0000245C File Offset: 0x0000065C
			public VoiceNode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x06000113 RID: 275 RVA: 0x00006854 File Offset: 0x00004A54
			// (set) Token: 0x06000114 RID: 276 RVA: 0x00006888 File Offset: 0x00004A88
			public unsafe Voice Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.VoiceNode.NativeFieldInfoPtr_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Voice>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.VoiceNode.NativeFieldInfoPtr_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000115 RID: 277 RVA: 0x000068B0 File Offset: 0x00004AB0
			// (set) Token: 0x06000116 RID: 278 RVA: 0x000068E4 File Offset: 0x00004AE4
			public unsafe VoiceManager.VoiceNode Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.VoiceNode.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VoiceManager.VoiceNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceManager.VoiceNode.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
