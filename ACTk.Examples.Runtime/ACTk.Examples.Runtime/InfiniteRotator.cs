using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples
{
	// Token: 0x02000006 RID: 6
	public class InfiniteRotator : MonoBehaviour
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00002B24 File Offset: 0x00000D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1156703, XrefRangeEnd = 1156706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InfiniteRotator.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002B68 File Offset: 0x00000D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1156706, XrefRangeEnd = 1156707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InfiniteRotator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InfiniteRotator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InfiniteRotator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002BB4 File Offset: 0x00000DB4
		// Note: this type is marked as 'beforefieldinit'.
		static InfiniteRotator()
		{
			Il2CppClassPointerStore<InfiniteRotator>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Runtime.dll", "CodeStage.AntiCheat.Examples", "InfiniteRotator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InfiniteRotator>.NativeClassPtr);
			InfiniteRotator.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfiniteRotator>.NativeClassPtr, "speed");
			InfiniteRotator.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRotator>.NativeClassPtr, 100663310);
			InfiniteRotator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRotator>.NativeClassPtr, 100663311);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002448 File Offset: 0x00000648
		public InfiniteRotator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002C20 File Offset: 0x00000E20
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002C48 File Offset: 0x00000E48
		public unsafe float speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InfiniteRotator.NativeFieldInfoPtr_speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InfiniteRotator.NativeFieldInfoPtr_speed)) = value;
			}
		}

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_speed;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
