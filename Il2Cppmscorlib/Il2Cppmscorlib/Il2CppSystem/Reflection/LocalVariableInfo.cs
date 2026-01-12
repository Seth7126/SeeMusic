using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200062F RID: 1583
	public class LocalVariableInfo : Object
	{
		// Token: 0x06004981 RID: 18817 RVA: 0x0018D278 File Offset: 0x0018B478
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalVariableInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalVariableInfo.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004982 RID: 18818 RVA: 0x0018D2C4 File Offset: 0x0018B4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343424, XrefRangeEnd = 1343434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LocalVariableInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004983 RID: 18819 RVA: 0x0018D31C File Offset: 0x0018B51C
		// Note: this type is marked as 'beforefieldinit'.
		static LocalVariableInfo()
		{
			Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "LocalVariableInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr);
			LocalVariableInfo.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr, "type");
			LocalVariableInfo.NativeFieldInfoPtr_is_pinned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr, "is_pinned");
			LocalVariableInfo.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr, "position");
			LocalVariableInfo.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr, 100673111);
			LocalVariableInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalVariableInfo>.NativeClassPtr, 100673112);
		}

		// Token: 0x06004984 RID: 18820 RVA: 0x0000215C File Offset: 0x0000035C
		public LocalVariableInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06004985 RID: 18821 RVA: 0x0018D3B0 File Offset: 0x0018B5B0
		// (set) Token: 0x06004986 RID: 18822 RVA: 0x0018D3E4 File Offset: 0x0018B5E4
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableInfo.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableInfo.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06004987 RID: 18823 RVA: 0x0018D40C File Offset: 0x0018B60C
		// (set) Token: 0x06004988 RID: 18824 RVA: 0x0018D434 File Offset: 0x0018B634
		public unsafe bool is_pinned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableInfo.NativeFieldInfoPtr_is_pinned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableInfo.NativeFieldInfoPtr_is_pinned)) = value;
			}
		}

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06004989 RID: 18825 RVA: 0x0018D458 File Offset: 0x0018B658
		// (set) Token: 0x0600498A RID: 18826 RVA: 0x0018D480 File Offset: 0x0018B680
		public unsafe ushort position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableInfo.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalVariableInfo.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x04003DD8 RID: 15832
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04003DD9 RID: 15833
		private static readonly IntPtr NativeFieldInfoPtr_is_pinned;

		// Token: 0x04003DDA RID: 15834
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04003DDB RID: 15835
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04003DDC RID: 15836
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
