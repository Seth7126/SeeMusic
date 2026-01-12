using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine.VFX
{
	// Token: 0x0200003F RID: 63
	public class VisualEffect : Behaviour
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00005284 File Offset: 0x00003484
		// (set) Token: 0x0600013C RID: 316 RVA: 0x000052D4 File Offset: 0x000034D4
		public unsafe float playRate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174543, XrefRangeEnd = 1174545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_get_playRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1174547, RefRangeEnd = 1174550, XrefRangeStart = 1174545, XrefRangeEnd = 1174547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_set_playRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00005328 File Offset: 0x00003528
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00005380 File Offset: 0x00003580
		public unsafe VisualEffectAsset visualEffectAsset
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1174552, RefRangeEnd = 1174556, XrefRangeStart = 1174550, XrefRangeEnd = 1174552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_get_visualEffectAsset_Public_get_VisualEffectAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualEffectAsset>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1174558, RefRangeEnd = 1174561, XrefRangeStart = 1174556, XrefRangeEnd = 1174558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_set_visualEffectAsset_Public_set_Void_VisualEffectAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000053DC File Offset: 0x000035DC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1174578, RefRangeEnd = 1174584, XrefRangeStart = 1174561, XrefRangeEnd = 1174578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXEventAttribute CreateVFXEventAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_CreateVFXEventAttribute_Public_VFXEventAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00005434 File Offset: 0x00003634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174584, XrefRangeEnd = 1174590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckValidVFXEventAttribute(VFXEventAttribute eventAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventAttribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_CheckValidVFXEventAttribute_Private_Void_VFXEventAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005490 File Offset: 0x00003690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174590, XrefRangeEnd = 1174592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEventFromScript(int eventNameID, VFXEventAttribute eventAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventNameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventAttribute);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SendEventFromScript_Private_Void_Int32_VFXEventAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000054FC File Offset: 0x000036FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1174607, RefRangeEnd = 1174609, XrefRangeStart = 1174592, XrefRangeEnd = 1174607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEvent(int eventNameID, VFXEventAttribute eventAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventNameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventAttribute);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SendEvent_Public_Void_Int32_VFXEventAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005568 File Offset: 0x00003768
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1174625, RefRangeEnd = 1174630, XrefRangeStart = 1174609, XrefRangeEnd = 1174625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEvent(string eventName, VFXEventAttribute eventAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventAttribute);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SendEvent_Public_Void_String_VFXEventAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000055DC File Offset: 0x000037DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174630, XrefRangeEnd = 1174632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEvent(int eventNameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventNameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SendEvent_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00005630 File Offset: 0x00003830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174632, XrefRangeEnd = 1174638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00005674 File Offset: 0x00003874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174640, RefRangeEnd = 1174641, XrefRangeStart = 1174638, XrefRangeEnd = 1174640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reinit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_Reinit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000056B8 File Offset: 0x000038B8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1174643, RefRangeEnd = 1174649, XrefRangeStart = 1174641, XrefRangeEnd = 1174643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasBool(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasBool_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000571C File Offset: 0x0000391C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1174651, RefRangeEnd = 1174654, XrefRangeStart = 1174649, XrefRangeEnd = 1174651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasInt(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasInt_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00005780 File Offset: 0x00003980
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174656, RefRangeEnd = 1174657, XrefRangeStart = 1174654, XrefRangeEnd = 1174656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasUInt(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasUInt_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000057E4 File Offset: 0x000039E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1174659, RefRangeEnd = 1174662, XrefRangeStart = 1174657, XrefRangeEnd = 1174659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasFloat(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasFloat_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00005848 File Offset: 0x00003A48
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1174664, RefRangeEnd = 1174680, XrefRangeStart = 1174662, XrefRangeEnd = 1174664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasVector3(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasVector3_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000058AC File Offset: 0x00003AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174680, XrefRangeEnd = 1174682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasVector4(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasVector4_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00005910 File Offset: 0x00003B10
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1174684, RefRangeEnd = 1174691, XrefRangeStart = 1174682, XrefRangeEnd = 1174684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasTexture(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasTexture_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00005974 File Offset: 0x00003B74
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1174693, RefRangeEnd = 1174699, XrefRangeStart = 1174691, XrefRangeEnd = 1174693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBool(int nameID, bool b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetBool_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000059DC File Offset: 0x00003BDC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1174701, RefRangeEnd = 1174705, XrefRangeStart = 1174699, XrefRangeEnd = 1174701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(int nameID, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00005A44 File Offset: 0x00003C44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174707, RefRangeEnd = 1174708, XrefRangeStart = 1174705, XrefRangeEnd = 1174707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUInt(int nameID, uint i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetUInt_Public_Void_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005AAC File Offset: 0x00003CAC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1174710, RefRangeEnd = 1174716, XrefRangeStart = 1174708, XrefRangeEnd = 1174710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(int nameID, float f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00005B14 File Offset: 0x00003D14
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1174718, RefRangeEnd = 1174736, XrefRangeStart = 1174716, XrefRangeEnd = 1174718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector3(int nameID, Vector3 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetVector3_Public_Void_Int32_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005B7C File Offset: 0x00003D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174736, XrefRangeEnd = 1174738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector4(int nameID, Vector4 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetVector4_Public_Void_Int32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00005BE4 File Offset: 0x00003DE4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1174740, RefRangeEnd = 1174747, XrefRangeStart = 1174738, XrefRangeEnd = 1174740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(int nameID, Texture t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00005C50 File Offset: 0x00003E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174747, XrefRangeEnd = 1174749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetFloat(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00005CB4 File Offset: 0x00003EB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174752, RefRangeEnd = 1174753, XrefRangeStart = 1174749, XrefRangeEnd = 1174752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasUInt(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasUInt_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00005D1C File Offset: 0x00003F1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174756, RefRangeEnd = 1174757, XrefRangeStart = 1174753, XrefRangeEnd = 1174756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasFloat(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasFloat_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00005D84 File Offset: 0x00003F84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174760, RefRangeEnd = 1174761, XrefRangeStart = 1174757, XrefRangeEnd = 1174760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasVector4(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasVector4_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005DEC File Offset: 0x00003FEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174764, RefRangeEnd = 1174765, XrefRangeStart = 1174761, XrefRangeEnd = 1174764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasTexture(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_HasTexture_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005E54 File Offset: 0x00004054
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1174768, RefRangeEnd = 1174792, XrefRangeStart = 1174765, XrefRangeEnd = 1174768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInt(string name, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005EC0 File Offset: 0x000040C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174795, RefRangeEnd = 1174796, XrefRangeStart = 1174792, XrefRangeEnd = 1174795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUInt(string name, uint i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetUInt_Public_Void_String_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00005F2C File Offset: 0x0000412C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1174799, RefRangeEnd = 1174810, XrefRangeStart = 1174796, XrefRangeEnd = 1174799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFloat(string name, float f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005F98 File Offset: 0x00004198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174813, RefRangeEnd = 1174814, XrefRangeStart = 1174810, XrefRangeEnd = 1174813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector4(string name, Vector4 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetVector4_Public_Void_String_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006004 File Offset: 0x00004204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174817, RefRangeEnd = 1174818, XrefRangeStart = 1174814, XrefRangeEnd = 1174817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(string name, Texture t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00006078 File Offset: 0x00004278
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1174821, RefRangeEnd = 1174824, XrefRangeStart = 1174818, XrefRangeEnd = 1174821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBool(string name, bool b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetBool_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000060E4 File Offset: 0x000042E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174826, RefRangeEnd = 1174827, XrefRangeStart = 1174824, XrefRangeEnd = 1174826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Simulate(float stepDeltaTime, uint stepCount = 1U)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stepDeltaTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stepCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_Simulate_Public_Void_Single_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000614C File Offset: 0x0000434C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174827, XrefRangeEnd = 1174847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VFXEventAttribute InvokeGetCachedEventAttributeForOutputEvent_Internal(VisualEffect source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_InvokeGetCachedEventAttributeForOutputEvent_Internal_Private_Static_VFXEventAttribute_VisualEffect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000061AC File Offset: 0x000043AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174847, XrefRangeEnd = 1174848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOutputEventReceived_Internal(VisualEffect source, int eventNameId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventNameId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_InvokeOutputEventReceived_Internal_Private_Static_Void_VisualEffect_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000620C File Offset: 0x0000440C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174848, XrefRangeEnd = 1174850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector3_Injected(int nameID, ref Vector3 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetVector3_Injected_Private_Void_Int32_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006274 File Offset: 0x00004474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174850, XrefRangeEnd = 1174852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVector4_Injected(int nameID, ref Vector4 v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffect.NativeMethodInfoPtr_SetVector4_Injected_Private_Void_Int32_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000062DC File Offset: 0x000044DC
		// Note: this type is marked as 'beforefieldinit'.
		static VisualEffect()
		{
			Il2CppClassPointerStore<VisualEffect>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VisualEffect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr);
			VisualEffect.NativeFieldInfoPtr_m_cachedEventAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, "m_cachedEventAttribute");
			VisualEffect.NativeFieldInfoPtr_outputEventReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, "outputEventReceived");
			VisualEffect.NativeMethodInfoPtr_get_playRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663367);
			VisualEffect.NativeMethodInfoPtr_set_playRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663368);
			VisualEffect.NativeMethodInfoPtr_get_visualEffectAsset_Public_get_VisualEffectAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663369);
			VisualEffect.NativeMethodInfoPtr_set_visualEffectAsset_Public_set_Void_VisualEffectAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663370);
			VisualEffect.NativeMethodInfoPtr_CreateVFXEventAttribute_Public_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663371);
			VisualEffect.NativeMethodInfoPtr_CheckValidVFXEventAttribute_Private_Void_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663372);
			VisualEffect.NativeMethodInfoPtr_SendEventFromScript_Private_Void_Int32_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663373);
			VisualEffect.NativeMethodInfoPtr_SendEvent_Public_Void_Int32_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663374);
			VisualEffect.NativeMethodInfoPtr_SendEvent_Public_Void_String_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663375);
			VisualEffect.NativeMethodInfoPtr_SendEvent_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663376);
			VisualEffect.NativeMethodInfoPtr_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663377);
			VisualEffect.NativeMethodInfoPtr_Reinit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663378);
			VisualEffect.NativeMethodInfoPtr_HasBool_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663379);
			VisualEffect.NativeMethodInfoPtr_HasInt_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663380);
			VisualEffect.NativeMethodInfoPtr_HasUInt_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663381);
			VisualEffect.NativeMethodInfoPtr_HasFloat_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663382);
			VisualEffect.NativeMethodInfoPtr_HasVector3_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663383);
			VisualEffect.NativeMethodInfoPtr_HasVector4_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663384);
			VisualEffect.NativeMethodInfoPtr_HasTexture_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663385);
			VisualEffect.NativeMethodInfoPtr_SetBool_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663386);
			VisualEffect.NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663387);
			VisualEffect.NativeMethodInfoPtr_SetUInt_Public_Void_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663388);
			VisualEffect.NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663389);
			VisualEffect.NativeMethodInfoPtr_SetVector3_Public_Void_Int32_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663390);
			VisualEffect.NativeMethodInfoPtr_SetVector4_Public_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663391);
			VisualEffect.NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663392);
			VisualEffect.NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663393);
			VisualEffect.NativeMethodInfoPtr_HasUInt_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663394);
			VisualEffect.NativeMethodInfoPtr_HasFloat_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663395);
			VisualEffect.NativeMethodInfoPtr_HasVector4_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663396);
			VisualEffect.NativeMethodInfoPtr_HasTexture_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663397);
			VisualEffect.NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663398);
			VisualEffect.NativeMethodInfoPtr_SetUInt_Public_Void_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663399);
			VisualEffect.NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663400);
			VisualEffect.NativeMethodInfoPtr_SetVector4_Public_Void_String_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663401);
			VisualEffect.NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663402);
			VisualEffect.NativeMethodInfoPtr_SetBool_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663403);
			VisualEffect.NativeMethodInfoPtr_Simulate_Public_Void_Single_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663404);
			VisualEffect.NativeMethodInfoPtr_InvokeGetCachedEventAttributeForOutputEvent_Internal_Private_Static_VFXEventAttribute_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663405);
			VisualEffect.NativeMethodInfoPtr_InvokeOutputEventReceived_Internal_Private_Static_Void_VisualEffect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663406);
			VisualEffect.NativeMethodInfoPtr_SetVector3_Injected_Private_Void_Int32_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663407);
			VisualEffect.NativeMethodInfoPtr_SetVector4_Injected_Private_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffect>.NativeClassPtr, 100663408);
			VisualEffect.get_pauseDelegateField = IL2CPP.ResolveICall<VisualEffect.get_pauseDelegate>("UnityEngine.VFX.VisualEffect::get_pause");
			VisualEffect.set_pauseDelegateField = IL2CPP.ResolveICall<VisualEffect.set_pauseDelegate>("UnityEngine.VFX.VisualEffect::set_pause");
			VisualEffect.get_startSeedDelegateField = IL2CPP.ResolveICall<VisualEffect.get_startSeedDelegate>("UnityEngine.VFX.VisualEffect::get_startSeed");
			VisualEffect.set_startSeedDelegateField = IL2CPP.ResolveICall<VisualEffect.set_startSeedDelegate>("UnityEngine.VFX.VisualEffect::set_startSeed");
			VisualEffect.get_resetSeedOnPlayDelegateField = IL2CPP.ResolveICall<VisualEffect.get_resetSeedOnPlayDelegate>("UnityEngine.VFX.VisualEffect::get_resetSeedOnPlay");
			VisualEffect.set_resetSeedOnPlayDelegateField = IL2CPP.ResolveICall<VisualEffect.set_resetSeedOnPlayDelegate>("UnityEngine.VFX.VisualEffect::set_resetSeedOnPlay");
			VisualEffect.get_initialEventIDDelegateField = IL2CPP.ResolveICall<VisualEffect.get_initialEventIDDelegate>("UnityEngine.VFX.VisualEffect::get_initialEventID");
			VisualEffect.set_initialEventIDDelegateField = IL2CPP.ResolveICall<VisualEffect.set_initialEventIDDelegate>("UnityEngine.VFX.VisualEffect::set_initialEventID");
			VisualEffect.get_initialEventNameDelegateField = IL2CPP.ResolveICall<VisualEffect.get_initialEventNameDelegate>("UnityEngine.VFX.VisualEffect::get_initialEventName");
			VisualEffect.set_initialEventNameDelegateField = IL2CPP.ResolveICall<VisualEffect.set_initialEventNameDelegate>("UnityEngine.VFX.VisualEffect::set_initialEventName");
			VisualEffect.get_culledDelegateField = IL2CPP.ResolveICall<VisualEffect.get_culledDelegate>("UnityEngine.VFX.VisualEffect::get_culled");
			VisualEffect.AdvanceOneFrameDelegateField = IL2CPP.ResolveICall<VisualEffect.AdvanceOneFrameDelegate>("UnityEngine.VFX.VisualEffect::AdvanceOneFrame");
			VisualEffect.ResetOverrideDelegateField = IL2CPP.ResolveICall<VisualEffect.ResetOverrideDelegate>("UnityEngine.VFX.VisualEffect::ResetOverride");
			VisualEffect.GetTextureDimensionDelegateField = IL2CPP.ResolveICall<VisualEffect.GetTextureDimensionDelegate>("UnityEngine.VFX.VisualEffect::GetTextureDimension");
			VisualEffect.HasVector2DelegateField = IL2CPP.ResolveICall<VisualEffect.HasVector2Delegate>("UnityEngine.VFX.VisualEffect::HasVector2");
			VisualEffect.HasMatrix4x4DelegateField = IL2CPP.ResolveICall<VisualEffect.HasMatrix4x4Delegate>("UnityEngine.VFX.VisualEffect::HasMatrix4x4");
			VisualEffect.HasAnimationCurveDelegateField = IL2CPP.ResolveICall<VisualEffect.HasAnimationCurveDelegate>("UnityEngine.VFX.VisualEffect::HasAnimationCurve");
			VisualEffect.HasGradientDelegateField = IL2CPP.ResolveICall<VisualEffect.HasGradientDelegate>("UnityEngine.VFX.VisualEffect::HasGradient");
			VisualEffect.HasMeshDelegateField = IL2CPP.ResolveICall<VisualEffect.HasMeshDelegate>("UnityEngine.VFX.VisualEffect::HasMesh");
			VisualEffect.HasSkinnedMeshRendererDelegateField = IL2CPP.ResolveICall<VisualEffect.HasSkinnedMeshRendererDelegate>("UnityEngine.VFX.VisualEffect::HasSkinnedMeshRenderer");
			VisualEffect.HasGraphicsBufferDelegateField = IL2CPP.ResolveICall<VisualEffect.HasGraphicsBufferDelegate>("UnityEngine.VFX.VisualEffect::HasGraphicsBuffer");
			VisualEffect.SetAnimationCurveDelegateField = IL2CPP.ResolveICall<VisualEffect.SetAnimationCurveDelegate>("UnityEngine.VFX.VisualEffect::SetAnimationCurve");
			VisualEffect.SetGradientDelegateField = IL2CPP.ResolveICall<VisualEffect.SetGradientDelegate>("UnityEngine.VFX.VisualEffect::SetGradient");
			VisualEffect.SetMeshDelegateField = IL2CPP.ResolveICall<VisualEffect.SetMeshDelegate>("UnityEngine.VFX.VisualEffect::SetMesh");
			VisualEffect.SetSkinnedMeshRendererDelegateField = IL2CPP.ResolveICall<VisualEffect.SetSkinnedMeshRendererDelegate>("UnityEngine.VFX.VisualEffect::SetSkinnedMeshRenderer");
			VisualEffect.SetGraphicsBufferDelegateField = IL2CPP.ResolveICall<VisualEffect.SetGraphicsBufferDelegate>("UnityEngine.VFX.VisualEffect::SetGraphicsBuffer");
			VisualEffect.GetBoolDelegateField = IL2CPP.ResolveICall<VisualEffect.GetBoolDelegate>("UnityEngine.VFX.VisualEffect::GetBool");
			VisualEffect.GetIntDelegateField = IL2CPP.ResolveICall<VisualEffect.GetIntDelegate>("UnityEngine.VFX.VisualEffect::GetInt");
			VisualEffect.GetUIntDelegateField = IL2CPP.ResolveICall<VisualEffect.GetUIntDelegate>("UnityEngine.VFX.VisualEffect::GetUInt");
			VisualEffect.GetTextureDelegateField = IL2CPP.ResolveICall<VisualEffect.GetTextureDelegate>("UnityEngine.VFX.VisualEffect::GetTexture");
			VisualEffect.GetMeshDelegateField = IL2CPP.ResolveICall<VisualEffect.GetMeshDelegate>("UnityEngine.VFX.VisualEffect::GetMesh");
			VisualEffect.GetSkinnedMeshRendererDelegateField = IL2CPP.ResolveICall<VisualEffect.GetSkinnedMeshRendererDelegate>("UnityEngine.VFX.VisualEffect::GetSkinnedMeshRenderer");
			VisualEffect.GetGraphicsBufferDelegateField = IL2CPP.ResolveICall<VisualEffect.GetGraphicsBufferDelegate>("UnityEngine.VFX.VisualEffect::GetGraphicsBuffer");
			VisualEffect.Internal_GetGradientDelegateField = IL2CPP.ResolveICall<VisualEffect.Internal_GetGradientDelegate>("UnityEngine.VFX.VisualEffect::Internal_GetGradient");
			VisualEffect.Internal_GetAnimationCurveDelegateField = IL2CPP.ResolveICall<VisualEffect.Internal_GetAnimationCurveDelegate>("UnityEngine.VFX.VisualEffect::Internal_GetAnimationCurve");
			VisualEffect.HasSystemDelegateField = IL2CPP.ResolveICall<VisualEffect.HasSystemDelegate>("UnityEngine.VFX.VisualEffect::HasSystem");
			VisualEffect.GetSpawnSystemInfoDelegateField = IL2CPP.ResolveICall<VisualEffect.GetSpawnSystemInfoDelegate>("UnityEngine.VFX.VisualEffect::GetSpawnSystemInfo");
			VisualEffect.HasAnySystemAwakeDelegateField = IL2CPP.ResolveICall<VisualEffect.HasAnySystemAwakeDelegate>("UnityEngine.VFX.VisualEffect::HasAnySystemAwake");
			VisualEffect.GetSystemNamesDelegateField = IL2CPP.ResolveICall<VisualEffect.GetSystemNamesDelegate>("UnityEngine.VFX.VisualEffect::GetSystemNames");
			VisualEffect.GetParticleSystemNamesDelegateField = IL2CPP.ResolveICall<VisualEffect.GetParticleSystemNamesDelegate>("UnityEngine.VFX.VisualEffect::GetParticleSystemNames");
			VisualEffect.GetOutputEventNamesDelegateField = IL2CPP.ResolveICall<VisualEffect.GetOutputEventNamesDelegate>("UnityEngine.VFX.VisualEffect::GetOutputEventNames");
			VisualEffect.GetSpawnSystemNamesDelegateField = IL2CPP.ResolveICall<VisualEffect.GetSpawnSystemNamesDelegate>("UnityEngine.VFX.VisualEffect::GetSpawnSystemNames");
			VisualEffect.get_aliveParticleCountDelegateField = IL2CPP.ResolveICall<VisualEffect.get_aliveParticleCountDelegate>("UnityEngine.VFX.VisualEffect::get_aliveParticleCount");
			VisualEffect.SetVector2_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.SetVector2_InjectedDelegate>("UnityEngine.VFX.VisualEffect::SetVector2_Injected");
			VisualEffect.SetMatrix4x4_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.SetMatrix4x4_InjectedDelegate>("UnityEngine.VFX.VisualEffect::SetMatrix4x4_Injected");
			VisualEffect.GetVector2_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.GetVector2_InjectedDelegate>("UnityEngine.VFX.VisualEffect::GetVector2_Injected");
			VisualEffect.GetVector3_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.GetVector3_InjectedDelegate>("UnityEngine.VFX.VisualEffect::GetVector3_Injected");
			VisualEffect.GetVector4_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.GetVector4_InjectedDelegate>("UnityEngine.VFX.VisualEffect::GetVector4_Injected");
			VisualEffect.GetMatrix4x4_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.GetMatrix4x4_InjectedDelegate>("UnityEngine.VFX.VisualEffect::GetMatrix4x4_Injected");
			VisualEffect.GetParticleSystemInfo_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.GetParticleSystemInfo_InjectedDelegate>("UnityEngine.VFX.VisualEffect::GetParticleSystemInfo_Injected");
			VisualEffect.GetComputedBounds_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.GetComputedBounds_InjectedDelegate>("UnityEngine.VFX.VisualEffect::GetComputedBounds_Injected");
			VisualEffect.GetCurrentPadding_InjectedDelegateField = IL2CPP.ResolveICall<VisualEffect.GetCurrentPadding_InjectedDelegate>("UnityEngine.VFX.VisualEffect::GetCurrentPadding_Injected");
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006988 File Offset: 0x00004B88
		public VisualEffect(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00006994 File Offset: 0x00004B94
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000069C8 File Offset: 0x00004BC8
		public unsafe VFXEventAttribute m_cachedEventAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffect.NativeFieldInfoPtr_m_cachedEventAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffect.NativeFieldInfoPtr_m_cachedEventAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000069F0 File Offset: 0x00004BF0
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00006A24 File Offset: 0x00004C24
		public unsafe Action<VFXOutputEventArgs> outputEventReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffect.NativeFieldInfoPtr_outputEventReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VFXOutputEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffect.NativeFieldInfoPtr_outputEventReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00006A49 File Offset: 0x00004C49
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00006A5B File Offset: 0x00004C5B
		public bool pause
		{
			get
			{
				return VisualEffect.get_pauseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VisualEffect.set_pauseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00006A71 File Offset: 0x00004C71
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00006A83 File Offset: 0x00004C83
		public uint startSeed
		{
			get
			{
				return VisualEffect.get_startSeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VisualEffect.set_startSeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00006A99 File Offset: 0x00004C99
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00006AAB File Offset: 0x00004CAB
		public bool resetSeedOnPlay
		{
			get
			{
				return VisualEffect.get_resetSeedOnPlayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VisualEffect.set_resetSeedOnPlayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006AC1 File Offset: 0x00004CC1
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00006AD3 File Offset: 0x00004CD3
		public int initialEventID
		{
			get
			{
				return VisualEffect.get_initialEventIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VisualEffect.set_initialEventIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00006AEC File Offset: 0x00004CEC
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00006B16 File Offset: 0x00004D16
		public string initialEventName
		{
			get
			{
				IntPtr intPtr = VisualEffect.get_initialEventNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				VisualEffect.set_initialEventNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00006B31 File Offset: 0x00004D31
		public bool culled
		{
			get
			{
				return VisualEffect.get_culledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00006B43 File Offset: 0x00004D43
		public void SendEvent(string eventName)
		{
			this.SendEvent(Shader.PropertyToID(eventName), null);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006B54 File Offset: 0x00004D54
		public void Play(VFXEventAttribute eventAttribute)
		{
			this.SendEvent(VisualEffectAsset.PlayEventID, eventAttribute);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00006B64 File Offset: 0x00004D64
		public void Stop(VFXEventAttribute eventAttribute)
		{
			this.SendEvent(VisualEffectAsset.StopEventID, eventAttribute);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006B74 File Offset: 0x00004D74
		public void Stop()
		{
			this.SendEvent(VisualEffectAsset.StopEventID);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00006B83 File Offset: 0x00004D83
		public void AdvanceOneFrame()
		{
			VisualEffect.AdvanceOneFrameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006B95 File Offset: 0x00004D95
		public void ResetOverride(int nameID)
		{
			VisualEffect.ResetOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006BAB File Offset: 0x00004DAB
		public TextureDimension GetTextureDimension(int nameID)
		{
			return VisualEffect.GetTextureDimensionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006BC1 File Offset: 0x00004DC1
		public bool HasVector2(int nameID)
		{
			return VisualEffect.HasVector2DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00006BD7 File Offset: 0x00004DD7
		public bool HasMatrix4x4(int nameID)
		{
			return VisualEffect.HasMatrix4x4DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00006BED File Offset: 0x00004DED
		public bool HasAnimationCurve(int nameID)
		{
			return VisualEffect.HasAnimationCurveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00006C03 File Offset: 0x00004E03
		public bool HasGradient(int nameID)
		{
			return VisualEffect.HasGradientDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006C19 File Offset: 0x00004E19
		public bool HasMesh(int nameID)
		{
			return VisualEffect.HasMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00006C2F File Offset: 0x00004E2F
		public bool HasSkinnedMeshRenderer(int nameID)
		{
			return VisualEffect.HasSkinnedMeshRendererDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006C45 File Offset: 0x00004E45
		public bool HasGraphicsBuffer(int nameID)
		{
			return VisualEffect.HasGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006C5B File Offset: 0x00004E5B
		public void SetVector2(int nameID, Vector2 v)
		{
			this.SetVector2_Injected(nameID, ref v);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006C66 File Offset: 0x00004E66
		public void SetMatrix4x4(int nameID, Matrix4x4 v)
		{
			this.SetMatrix4x4_Injected(nameID, ref v);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006C71 File Offset: 0x00004E71
		public void SetAnimationCurve(int nameID, AnimationCurve c)
		{
			VisualEffect.SetAnimationCurveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(c));
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006C90 File Offset: 0x00004E90
		public void SetGradient(int nameID, Gradient g)
		{
			VisualEffect.SetGradientDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(g));
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006CAF File Offset: 0x00004EAF
		public void SetMesh(int nameID, Mesh m)
		{
			VisualEffect.SetMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(m));
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006CCE File Offset: 0x00004ECE
		public void SetSkinnedMeshRenderer(int nameID, SkinnedMeshRenderer m)
		{
			VisualEffect.SetSkinnedMeshRendererDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(m));
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006CED File Offset: 0x00004EED
		public void SetGraphicsBuffer(int nameID, GraphicsBuffer g)
		{
			VisualEffect.SetGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(g));
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006D0C File Offset: 0x00004F0C
		public bool GetBool(int nameID)
		{
			return VisualEffect.GetBoolDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00006D22 File Offset: 0x00004F22
		public int GetInt(int nameID)
		{
			return VisualEffect.GetIntDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00006D38 File Offset: 0x00004F38
		public uint GetUInt(int nameID)
		{
			return VisualEffect.GetUIntDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00006D50 File Offset: 0x00004F50
		public Vector2 GetVector2(int nameID)
		{
			Vector2 vector;
			this.GetVector2_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00006D68 File Offset: 0x00004F68
		public Vector3 GetVector3(int nameID)
		{
			Vector3 vector;
			this.GetVector3_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006D80 File Offset: 0x00004F80
		public Vector4 GetVector4(int nameID)
		{
			Vector4 vector;
			this.GetVector4_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006D98 File Offset: 0x00004F98
		public Matrix4x4 GetMatrix4x4(int nameID)
		{
			Matrix4x4 matrix4x;
			this.GetMatrix4x4_Injected(nameID, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006DB0 File Offset: 0x00004FB0
		public Texture GetTexture(int nameID)
		{
			IntPtr intPtr = VisualEffect.GetTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00006DEC File Offset: 0x00004FEC
		public Mesh GetMesh(int nameID)
		{
			IntPtr intPtr = VisualEffect.GetMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00006E28 File Offset: 0x00005028
		public SkinnedMeshRenderer GetSkinnedMeshRenderer(int nameID)
		{
			IntPtr intPtr = VisualEffect.GetSkinnedMeshRendererDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SkinnedMeshRenderer>(intPtr2) : null;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00006E64 File Offset: 0x00005064
		public GraphicsBuffer GetGraphicsBuffer(int nameID)
		{
			IntPtr intPtr = VisualEffect.GetGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00006EA0 File Offset: 0x000050A0
		public Gradient GetGradient(int nameID)
		{
			Gradient gradient = new Gradient();
			this.Internal_GetGradient(nameID, gradient);
			return gradient;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006EC2 File Offset: 0x000050C2
		public void Internal_GetGradient(int nameID, Gradient gradient)
		{
			VisualEffect.Internal_GetGradientDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(gradient));
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00006EE4 File Offset: 0x000050E4
		public AnimationCurve GetAnimationCurve(int nameID)
		{
			AnimationCurve animationCurve = new AnimationCurve();
			this.Internal_GetAnimationCurve(nameID, animationCurve);
			return animationCurve;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00006F06 File Offset: 0x00005106
		public void Internal_GetAnimationCurve(int nameID, AnimationCurve curve)
		{
			VisualEffect.Internal_GetAnimationCurveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00006F25 File Offset: 0x00005125
		public bool HasSystem(int nameID)
		{
			return VisualEffect.HasSystemDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00006F3C File Offset: 0x0000513C
		public VFXParticleSystemInfo GetParticleSystemInfo(int nameID)
		{
			VFXParticleSystemInfo vfxparticleSystemInfo;
			this.GetParticleSystemInfo_Injected(nameID, out vfxparticleSystemInfo);
			return vfxparticleSystemInfo;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00006F53 File Offset: 0x00005153
		public void GetSpawnSystemInfo(int nameID, IntPtr spawnerState)
		{
			VisualEffect.GetSpawnSystemInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, spawnerState);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00006F6D File Offset: 0x0000516D
		public bool HasAnySystemAwake()
		{
			return VisualEffect.HasAnySystemAwakeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00006F80 File Offset: 0x00005180
		public Bounds GetComputedBounds(int nameID)
		{
			Bounds bounds;
			this.GetComputedBounds_Injected(nameID, out bounds);
			return bounds;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00006F98 File Offset: 0x00005198
		public Vector3 GetCurrentPadding(int nameID)
		{
			Vector3 vector;
			this.GetCurrentPadding_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00006FB0 File Offset: 0x000051B0
		public void GetSpawnSystemInfo(int nameID, VFXSpawnerState spawnState)
		{
			bool flag = spawnState == null;
			if (flag)
			{
				throw new NullReferenceException("GetSpawnSystemInfo expects a non null VFXSpawnerState.");
			}
			IntPtr ptr = spawnState.GetPtr();
			bool flag2 = ptr == IntPtr.Zero;
			if (flag2)
			{
				throw new NullReferenceException("GetSpawnSystemInfo use an unexpected not owned VFXSpawnerState.");
			}
			this.GetSpawnSystemInfo(nameID, ptr);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00006FFC File Offset: 0x000051FC
		public VFXSpawnerState GetSpawnSystemInfo(int nameID)
		{
			VFXSpawnerState vfxspawnerState = new VFXSpawnerState();
			this.GetSpawnSystemInfo(nameID, vfxspawnerState);
			return vfxspawnerState;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000701E File Offset: 0x0000521E
		public void GetSystemNames(List<string> names)
		{
			VisualEffect.GetSystemNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(names));
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00007039 File Offset: 0x00005239
		public void GetParticleSystemNames(List<string> names)
		{
			VisualEffect.GetParticleSystemNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(names));
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00007054 File Offset: 0x00005254
		public void GetOutputEventNames(List<string> names)
		{
			VisualEffect.GetOutputEventNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(names));
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000706F File Offset: 0x0000526F
		public void GetSpawnSystemNames(List<string> names)
		{
			VisualEffect.GetSpawnSystemNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(names));
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000708A File Offset: 0x0000528A
		public void ResetOverride(string name)
		{
			this.ResetOverride(Shader.PropertyToID(name));
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000709C File Offset: 0x0000529C
		public bool HasInt(string name)
		{
			return this.HasInt(Shader.PropertyToID(name));
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000070BC File Offset: 0x000052BC
		public bool HasVector2(string name)
		{
			return this.HasVector2(Shader.PropertyToID(name));
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000070DC File Offset: 0x000052DC
		public bool HasVector3(string name)
		{
			return this.HasVector3(Shader.PropertyToID(name));
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000070FC File Offset: 0x000052FC
		public bool HasMatrix4x4(string name)
		{
			return this.HasMatrix4x4(Shader.PropertyToID(name));
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000711C File Offset: 0x0000531C
		public TextureDimension GetTextureDimension(string name)
		{
			return this.GetTextureDimension(Shader.PropertyToID(name));
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000713C File Offset: 0x0000533C
		public bool HasAnimationCurve(string name)
		{
			return this.HasAnimationCurve(Shader.PropertyToID(name));
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000715C File Offset: 0x0000535C
		public bool HasGradient(string name)
		{
			return this.HasGradient(Shader.PropertyToID(name));
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000717C File Offset: 0x0000537C
		public bool HasMesh(string name)
		{
			return this.HasMesh(Shader.PropertyToID(name));
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000719C File Offset: 0x0000539C
		public bool HasSkinnedMeshRenderer(string name)
		{
			return this.HasSkinnedMeshRenderer(Shader.PropertyToID(name));
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000071BC File Offset: 0x000053BC
		public bool HasGraphicsBuffer(string name)
		{
			return this.HasGraphicsBuffer(Shader.PropertyToID(name));
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000071DC File Offset: 0x000053DC
		public bool HasBool(string name)
		{
			return this.HasBool(Shader.PropertyToID(name));
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000071FA File Offset: 0x000053FA
		public void SetVector2(string name, Vector2 v)
		{
			this.SetVector2(Shader.PropertyToID(name), v);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000720B File Offset: 0x0000540B
		public void SetVector3(string name, Vector3 v)
		{
			this.SetVector3(Shader.PropertyToID(name), v);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000721C File Offset: 0x0000541C
		public void SetMatrix4x4(string name, Matrix4x4 v)
		{
			this.SetMatrix4x4(Shader.PropertyToID(name), v);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000722D File Offset: 0x0000542D
		public void SetAnimationCurve(string name, AnimationCurve c)
		{
			this.SetAnimationCurve(Shader.PropertyToID(name), c);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000723E File Offset: 0x0000543E
		public void SetGradient(string name, Gradient g)
		{
			this.SetGradient(Shader.PropertyToID(name), g);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000724F File Offset: 0x0000544F
		public void SetMesh(string name, Mesh m)
		{
			this.SetMesh(Shader.PropertyToID(name), m);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007260 File Offset: 0x00005460
		public void SetSkinnedMeshRenderer(string name, SkinnedMeshRenderer m)
		{
			this.SetSkinnedMeshRenderer(Shader.PropertyToID(name), m);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00007271 File Offset: 0x00005471
		public void SetGraphicsBuffer(string name, GraphicsBuffer g)
		{
			this.SetGraphicsBuffer(Shader.PropertyToID(name), g);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00007284 File Offset: 0x00005484
		public int GetInt(string name)
		{
			return this.GetInt(Shader.PropertyToID(name));
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000072A4 File Offset: 0x000054A4
		public uint GetUInt(string name)
		{
			return this.GetUInt(Shader.PropertyToID(name));
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000072C4 File Offset: 0x000054C4
		public float GetFloat(string name)
		{
			return this.GetFloat(Shader.PropertyToID(name));
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000072E4 File Offset: 0x000054E4
		public Vector2 GetVector2(string name)
		{
			return this.GetVector2(Shader.PropertyToID(name));
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007304 File Offset: 0x00005504
		public Vector3 GetVector3(string name)
		{
			return this.GetVector3(Shader.PropertyToID(name));
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00007324 File Offset: 0x00005524
		public Vector4 GetVector4(string name)
		{
			return this.GetVector4(Shader.PropertyToID(name));
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00007344 File Offset: 0x00005544
		public Matrix4x4 GetMatrix4x4(string name)
		{
			return this.GetMatrix4x4(Shader.PropertyToID(name));
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007364 File Offset: 0x00005564
		public Texture GetTexture(string name)
		{
			return this.GetTexture(Shader.PropertyToID(name));
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007384 File Offset: 0x00005584
		public Mesh GetMesh(string name)
		{
			return this.GetMesh(Shader.PropertyToID(name));
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000073A4 File Offset: 0x000055A4
		public SkinnedMeshRenderer GetSkinnedMeshRenderer(string name)
		{
			return this.GetSkinnedMeshRenderer(Shader.PropertyToID(name));
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000073C4 File Offset: 0x000055C4
		public GraphicsBuffer GetGraphicsBuffer(string name)
		{
			return this.GetGraphicsBuffer(Shader.PropertyToID(name));
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000073E4 File Offset: 0x000055E4
		public bool GetBool(string name)
		{
			return this.GetBool(Shader.PropertyToID(name));
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007404 File Offset: 0x00005604
		public AnimationCurve GetAnimationCurve(string name)
		{
			return this.GetAnimationCurve(Shader.PropertyToID(name));
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00007424 File Offset: 0x00005624
		public Gradient GetGradient(string name)
		{
			return this.GetGradient(Shader.PropertyToID(name));
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007444 File Offset: 0x00005644
		public bool HasSystem(string name)
		{
			return this.HasSystem(Shader.PropertyToID(name));
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007464 File Offset: 0x00005664
		public VFXParticleSystemInfo GetParticleSystemInfo(string name)
		{
			return this.GetParticleSystemInfo(Shader.PropertyToID(name));
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00007484 File Offset: 0x00005684
		public VFXSpawnerState GetSpawnSystemInfo(string name)
		{
			return this.GetSpawnSystemInfo(Shader.PropertyToID(name));
		}

		// Token: 0x060001CB RID: 459 RVA: 0x000074A4 File Offset: 0x000056A4
		public Bounds GetComputedBounds(string name)
		{
			return this.GetComputedBounds(Shader.PropertyToID(name));
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000074C4 File Offset: 0x000056C4
		public Vector3 GetCurrentPadding(string name)
		{
			return this.GetCurrentPadding(Shader.PropertyToID(name));
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001CD RID: 461 RVA: 0x000074E2 File Offset: 0x000056E2
		public int aliveParticleCount
		{
			get
			{
				return VisualEffect.get_aliveParticleCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000074F4 File Offset: 0x000056F4
		public void SetVector2_Injected(int nameID, ref Vector2 v)
		{
			VisualEffect.SetVector2_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, ref v);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000750E File Offset: 0x0000570E
		public void SetMatrix4x4_Injected(int nameID, ref Matrix4x4 v)
		{
			VisualEffect.SetMatrix4x4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, ref v);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007528 File Offset: 0x00005728
		public void GetVector2_Injected(int nameID, out Vector2 ret)
		{
			VisualEffect.GetVector2_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00007542 File Offset: 0x00005742
		public void GetVector3_Injected(int nameID, out Vector3 ret)
		{
			VisualEffect.GetVector3_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000755C File Offset: 0x0000575C
		public void GetVector4_Injected(int nameID, out Vector4 ret)
		{
			VisualEffect.GetVector4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007576 File Offset: 0x00005776
		public void GetMatrix4x4_Injected(int nameID, out Matrix4x4 ret)
		{
			VisualEffect.GetMatrix4x4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00007590 File Offset: 0x00005790
		public void GetParticleSystemInfo_Injected(int nameID, out VFXParticleSystemInfo ret)
		{
			VisualEffect.GetParticleSystemInfo_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000075AA File Offset: 0x000057AA
		public void GetComputedBounds_Injected(int nameID, out Bounds ret)
		{
			VisualEffect.GetComputedBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000075C4 File Offset: 0x000057C4
		public void GetCurrentPadding_Injected(int nameID, out Vector3 ret)
		{
			VisualEffect.GetCurrentPadding_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_m_cachedEventAttribute;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_outputEventReceived;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_get_playRate_Public_get_Single_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_set_playRate_Public_set_Void_Single_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_get_visualEffectAsset_Public_get_VisualEffectAsset_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_set_visualEffectAsset_Public_set_Void_VisualEffectAsset_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_CreateVFXEventAttribute_Public_VFXEventAttribute_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_CheckValidVFXEventAttribute_Private_Void_VFXEventAttribute_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_SendEventFromScript_Private_Void_Int32_VFXEventAttribute_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Public_Void_Int32_VFXEventAttribute_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Public_Void_String_VFXEventAttribute_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Public_Void_Int32_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_Reinit_Public_Void_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_HasBool_Public_Boolean_Int32_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_HasInt_Public_Boolean_Int32_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_HasUInt_Public_Boolean_Int32_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_HasFloat_Public_Boolean_Int32_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_HasVector3_Public_Boolean_Int32_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_HasVector4_Public_Boolean_Int32_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_HasTexture_Public_Boolean_Int32_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_SetBool_Public_Void_Int32_Boolean_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_Int32_Int32_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_SetUInt_Public_Void_Int32_UInt32_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_Int32_Single_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_SetVector3_Public_Void_Int32_Vector3_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_SetVector4_Public_Void_Int32_Vector4_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_Int32_Texture_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_HasUInt_Public_Boolean_String_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_HasFloat_Public_Boolean_String_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_HasVector4_Public_Boolean_String_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_HasTexture_Public_Boolean_String_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Void_String_Int32_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_SetUInt_Public_Void_String_UInt32_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Void_String_Single_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_SetVector4_Public_Void_String_Vector4_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Public_Void_String_Texture_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_SetBool_Public_Void_String_Boolean_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_Simulate_Public_Void_Single_UInt32_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_InvokeGetCachedEventAttributeForOutputEvent_Internal_Private_Static_VFXEventAttribute_VisualEffect_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOutputEventReceived_Internal_Private_Static_Void_VisualEffect_Int32_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_SetVector3_Injected_Private_Void_Int32_byref_Vector3_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_SetVector4_Injected_Private_Void_Int32_byref_Vector4_0;

		// Token: 0x040000BB RID: 187
		private static readonly VisualEffect.get_pauseDelegate get_pauseDelegateField;

		// Token: 0x040000BC RID: 188
		private static readonly VisualEffect.set_pauseDelegate set_pauseDelegateField;

		// Token: 0x040000BD RID: 189
		private static readonly VisualEffect.get_startSeedDelegate get_startSeedDelegateField;

		// Token: 0x040000BE RID: 190
		private static readonly VisualEffect.set_startSeedDelegate set_startSeedDelegateField;

		// Token: 0x040000BF RID: 191
		private static readonly VisualEffect.get_resetSeedOnPlayDelegate get_resetSeedOnPlayDelegateField;

		// Token: 0x040000C0 RID: 192
		private static readonly VisualEffect.set_resetSeedOnPlayDelegate set_resetSeedOnPlayDelegateField;

		// Token: 0x040000C1 RID: 193
		private static readonly VisualEffect.get_initialEventIDDelegate get_initialEventIDDelegateField;

		// Token: 0x040000C2 RID: 194
		private static readonly VisualEffect.set_initialEventIDDelegate set_initialEventIDDelegateField;

		// Token: 0x040000C3 RID: 195
		private static readonly VisualEffect.get_initialEventNameDelegate get_initialEventNameDelegateField;

		// Token: 0x040000C4 RID: 196
		private static readonly VisualEffect.set_initialEventNameDelegate set_initialEventNameDelegateField;

		// Token: 0x040000C5 RID: 197
		private static readonly VisualEffect.get_culledDelegate get_culledDelegateField;

		// Token: 0x040000C6 RID: 198
		private static readonly VisualEffect.AdvanceOneFrameDelegate AdvanceOneFrameDelegateField;

		// Token: 0x040000C7 RID: 199
		private static readonly VisualEffect.ResetOverrideDelegate ResetOverrideDelegateField;

		// Token: 0x040000C8 RID: 200
		private static readonly VisualEffect.GetTextureDimensionDelegate GetTextureDimensionDelegateField;

		// Token: 0x040000C9 RID: 201
		private static readonly VisualEffect.HasVector2Delegate HasVector2DelegateField;

		// Token: 0x040000CA RID: 202
		private static readonly VisualEffect.HasMatrix4x4Delegate HasMatrix4x4DelegateField;

		// Token: 0x040000CB RID: 203
		private static readonly VisualEffect.HasAnimationCurveDelegate HasAnimationCurveDelegateField;

		// Token: 0x040000CC RID: 204
		private static readonly VisualEffect.HasGradientDelegate HasGradientDelegateField;

		// Token: 0x040000CD RID: 205
		private static readonly VisualEffect.HasMeshDelegate HasMeshDelegateField;

		// Token: 0x040000CE RID: 206
		private static readonly VisualEffect.HasSkinnedMeshRendererDelegate HasSkinnedMeshRendererDelegateField;

		// Token: 0x040000CF RID: 207
		private static readonly VisualEffect.HasGraphicsBufferDelegate HasGraphicsBufferDelegateField;

		// Token: 0x040000D0 RID: 208
		private static readonly VisualEffect.SetAnimationCurveDelegate SetAnimationCurveDelegateField;

		// Token: 0x040000D1 RID: 209
		private static readonly VisualEffect.SetGradientDelegate SetGradientDelegateField;

		// Token: 0x040000D2 RID: 210
		private static readonly VisualEffect.SetMeshDelegate SetMeshDelegateField;

		// Token: 0x040000D3 RID: 211
		private static readonly VisualEffect.SetSkinnedMeshRendererDelegate SetSkinnedMeshRendererDelegateField;

		// Token: 0x040000D4 RID: 212
		private static readonly VisualEffect.SetGraphicsBufferDelegate SetGraphicsBufferDelegateField;

		// Token: 0x040000D5 RID: 213
		private static readonly VisualEffect.GetBoolDelegate GetBoolDelegateField;

		// Token: 0x040000D6 RID: 214
		private static readonly VisualEffect.GetIntDelegate GetIntDelegateField;

		// Token: 0x040000D7 RID: 215
		private static readonly VisualEffect.GetUIntDelegate GetUIntDelegateField;

		// Token: 0x040000D8 RID: 216
		private static readonly VisualEffect.GetTextureDelegate GetTextureDelegateField;

		// Token: 0x040000D9 RID: 217
		private static readonly VisualEffect.GetMeshDelegate GetMeshDelegateField;

		// Token: 0x040000DA RID: 218
		private static readonly VisualEffect.GetSkinnedMeshRendererDelegate GetSkinnedMeshRendererDelegateField;

		// Token: 0x040000DB RID: 219
		private static readonly VisualEffect.GetGraphicsBufferDelegate GetGraphicsBufferDelegateField;

		// Token: 0x040000DC RID: 220
		private static readonly VisualEffect.Internal_GetGradientDelegate Internal_GetGradientDelegateField;

		// Token: 0x040000DD RID: 221
		private static readonly VisualEffect.Internal_GetAnimationCurveDelegate Internal_GetAnimationCurveDelegateField;

		// Token: 0x040000DE RID: 222
		private static readonly VisualEffect.HasSystemDelegate HasSystemDelegateField;

		// Token: 0x040000DF RID: 223
		private static readonly VisualEffect.GetSpawnSystemInfoDelegate GetSpawnSystemInfoDelegateField;

		// Token: 0x040000E0 RID: 224
		private static readonly VisualEffect.HasAnySystemAwakeDelegate HasAnySystemAwakeDelegateField;

		// Token: 0x040000E1 RID: 225
		private static readonly VisualEffect.GetSystemNamesDelegate GetSystemNamesDelegateField;

		// Token: 0x040000E2 RID: 226
		private static readonly VisualEffect.GetParticleSystemNamesDelegate GetParticleSystemNamesDelegateField;

		// Token: 0x040000E3 RID: 227
		private static readonly VisualEffect.GetOutputEventNamesDelegate GetOutputEventNamesDelegateField;

		// Token: 0x040000E4 RID: 228
		private static readonly VisualEffect.GetSpawnSystemNamesDelegate GetSpawnSystemNamesDelegateField;

		// Token: 0x040000E5 RID: 229
		private static readonly VisualEffect.get_aliveParticleCountDelegate get_aliveParticleCountDelegateField;

		// Token: 0x040000E6 RID: 230
		private static readonly VisualEffect.SetVector2_InjectedDelegate SetVector2_InjectedDelegateField;

		// Token: 0x040000E7 RID: 231
		private static readonly VisualEffect.SetMatrix4x4_InjectedDelegate SetMatrix4x4_InjectedDelegateField;

		// Token: 0x040000E8 RID: 232
		private static readonly VisualEffect.GetVector2_InjectedDelegate GetVector2_InjectedDelegateField;

		// Token: 0x040000E9 RID: 233
		private static readonly VisualEffect.GetVector3_InjectedDelegate GetVector3_InjectedDelegateField;

		// Token: 0x040000EA RID: 234
		private static readonly VisualEffect.GetVector4_InjectedDelegate GetVector4_InjectedDelegateField;

		// Token: 0x040000EB RID: 235
		private static readonly VisualEffect.GetMatrix4x4_InjectedDelegate GetMatrix4x4_InjectedDelegateField;

		// Token: 0x040000EC RID: 236
		private static readonly VisualEffect.GetParticleSystemInfo_InjectedDelegate GetParticleSystemInfo_InjectedDelegateField;

		// Token: 0x040000ED RID: 237
		private static readonly VisualEffect.GetComputedBounds_InjectedDelegate GetComputedBounds_InjectedDelegateField;

		// Token: 0x040000EE RID: 238
		private static readonly VisualEffect.GetCurrentPadding_InjectedDelegate GetCurrentPadding_InjectedDelegateField;

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x060001D8 RID: 472
		private delegate bool get_pauseDelegate(IntPtr @this);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x060001DA RID: 474
		private delegate void set_pauseDelegate(IntPtr @this, bool value);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x060001DC RID: 476
		private delegate uint get_startSeedDelegate(IntPtr @this);

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x060001DE RID: 478
		private delegate void set_startSeedDelegate(IntPtr @this, uint value);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x060001E0 RID: 480
		private delegate bool get_resetSeedOnPlayDelegate(IntPtr @this);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x060001E2 RID: 482
		private delegate void set_resetSeedOnPlayDelegate(IntPtr @this, bool value);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x060001E4 RID: 484
		private delegate int get_initialEventIDDelegate(IntPtr @this);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x060001E6 RID: 486
		private delegate void set_initialEventIDDelegate(IntPtr @this, int value);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x060001E8 RID: 488
		private delegate IntPtr get_initialEventNameDelegate(IntPtr @this);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x060001EA RID: 490
		private delegate void set_initialEventNameDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x060001EC RID: 492
		private delegate bool get_culledDelegate(IntPtr @this);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x060001EE RID: 494
		private delegate void AdvanceOneFrameDelegate(IntPtr @this);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x060001F0 RID: 496
		private delegate void ResetOverrideDelegate(IntPtr @this, int nameID);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x060001F2 RID: 498
		private delegate TextureDimension GetTextureDimensionDelegate(IntPtr @this, int nameID);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x060001F4 RID: 500
		private delegate bool HasVector2Delegate(IntPtr @this, int nameID);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x060001F6 RID: 502
		private delegate bool HasMatrix4x4Delegate(IntPtr @this, int nameID);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x060001F8 RID: 504
		private delegate bool HasAnimationCurveDelegate(IntPtr @this, int nameID);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x060001FA RID: 506
		private delegate bool HasGradientDelegate(IntPtr @this, int nameID);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x060001FC RID: 508
		private delegate bool HasMeshDelegate(IntPtr @this, int nameID);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x060001FE RID: 510
		private delegate bool HasSkinnedMeshRendererDelegate(IntPtr @this, int nameID);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000200 RID: 512
		private delegate bool HasGraphicsBufferDelegate(IntPtr @this, int nameID);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000202 RID: 514
		private delegate void SetAnimationCurveDelegate(IntPtr @this, int nameID, IntPtr c);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000204 RID: 516
		private delegate void SetGradientDelegate(IntPtr @this, int nameID, IntPtr g);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000206 RID: 518
		private delegate void SetMeshDelegate(IntPtr @this, int nameID, IntPtr m);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x06000208 RID: 520
		private delegate void SetSkinnedMeshRendererDelegate(IntPtr @this, int nameID, IntPtr m);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x0600020A RID: 522
		private delegate void SetGraphicsBufferDelegate(IntPtr @this, int nameID, IntPtr g);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x0600020C RID: 524
		private delegate bool GetBoolDelegate(IntPtr @this, int nameID);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x0600020E RID: 526
		private delegate int GetIntDelegate(IntPtr @this, int nameID);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x06000210 RID: 528
		private delegate uint GetUIntDelegate(IntPtr @this, int nameID);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x06000212 RID: 530
		private delegate IntPtr GetTextureDelegate(IntPtr @this, int nameID);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000214 RID: 532
		private delegate IntPtr GetMeshDelegate(IntPtr @this, int nameID);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x06000216 RID: 534
		private delegate IntPtr GetSkinnedMeshRendererDelegate(IntPtr @this, int nameID);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x06000218 RID: 536
		private delegate IntPtr GetGraphicsBufferDelegate(IntPtr @this, int nameID);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x0600021A RID: 538
		private delegate void Internal_GetGradientDelegate(IntPtr @this, int nameID, IntPtr gradient);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x0600021C RID: 540
		private delegate void Internal_GetAnimationCurveDelegate(IntPtr @this, int nameID, IntPtr curve);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x0600021E RID: 542
		private delegate bool HasSystemDelegate(IntPtr @this, int nameID);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x06000220 RID: 544
		private delegate void GetSpawnSystemInfoDelegate(IntPtr @this, int nameID, IntPtr spawnerState);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x06000222 RID: 546
		private delegate bool HasAnySystemAwakeDelegate(IntPtr @this);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000224 RID: 548
		private delegate void GetSystemNamesDelegate(IntPtr @this, IntPtr names);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x06000226 RID: 550
		private delegate void GetParticleSystemNamesDelegate(IntPtr @this, IntPtr names);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x06000228 RID: 552
		private delegate void GetOutputEventNamesDelegate(IntPtr @this, IntPtr names);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x0600022A RID: 554
		private delegate void GetSpawnSystemNamesDelegate(IntPtr @this, IntPtr names);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x0600022C RID: 556
		private delegate int get_aliveParticleCountDelegate(IntPtr @this);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x0600022E RID: 558
		private delegate void SetVector2_InjectedDelegate(IntPtr @this, int nameID, IntPtr v);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x06000230 RID: 560
		private delegate void SetMatrix4x4_InjectedDelegate(IntPtr @this, int nameID, IntPtr v);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x06000232 RID: 562
		private delegate void GetVector2_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x06000234 RID: 564
		private delegate void GetVector3_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x06000236 RID: 566
		private delegate void GetVector4_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x06000238 RID: 568
		private delegate void GetMatrix4x4_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x0600023A RID: 570
		private delegate void GetParticleSystemInfo_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x0600023C RID: 572
		private delegate void GetComputedBounds_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x0600023E RID: 574
		private delegate void GetCurrentPadding_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);
	}
}
