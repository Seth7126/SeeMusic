using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples
{
	// Token: 0x02000007 RID: 7
	public class InfiniteRotatorReliable : MonoBehaviour
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002C6C File Offset: 0x00000E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1156707, XrefRangeEnd = 1156713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InfiniteRotatorReliable.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002CB0 File Offset: 0x00000EB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1156713, XrefRangeEnd = 1156716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InfiniteRotatorReliable.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002CF4 File Offset: 0x00000EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InfiniteRotatorReliable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InfiniteRotatorReliable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InfiniteRotatorReliable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002D40 File Offset: 0x00000F40
		// Note: this type is marked as 'beforefieldinit'.
		static InfiniteRotatorReliable()
		{
			Il2CppClassPointerStore<InfiniteRotatorReliable>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Runtime.dll", "CodeStage.AntiCheat.Examples", "InfiniteRotatorReliable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InfiniteRotatorReliable>.NativeClassPtr);
			InfiniteRotatorReliable.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InfiniteRotatorReliable>.NativeClassPtr, "speed");
			InfiniteRotatorReliable.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRotatorReliable>.NativeClassPtr, 100663312);
			InfiniteRotatorReliable.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRotatorReliable>.NativeClassPtr, 100663313);
			InfiniteRotatorReliable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InfiniteRotatorReliable>.NativeClassPtr, 100663314);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002448 File Offset: 0x00000648
		public InfiniteRotatorReliable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002DC0 File Offset: 0x00000FC0
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public unsafe float speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InfiniteRotatorReliable.NativeFieldInfoPtr_speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InfiniteRotatorReliable.NativeFieldInfoPtr_speed)) = value;
			}
		}

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeFieldInfoPtr_speed;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
