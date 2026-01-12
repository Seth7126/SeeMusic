using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050D RID: 1293
	public sealed class SerStack : Object
	{
		// Token: 0x06004088 RID: 16520 RVA: 0x0015F870 File Offset: 0x0015DA70
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1333712, RefRangeEnd = 1333720, XrefRangeStart = 1333706, XrefRangeEnd = 1333712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerStack(string stackId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerStack>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stackId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerStack.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004089 RID: 16521 RVA: 0x0015F8D4 File Offset: 0x0015DAD4
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1333731, RefRangeEnd = 1333755, XrefRangeStart = 1333720, XrefRangeEnd = 1333731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerStack.NativeMethodInfoPtr_Push_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600408A RID: 16522 RVA: 0x0015F930 File Offset: 0x0015DB30
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1333756, RefRangeEnd = 1333760, XrefRangeStart = 1333755, XrefRangeEnd = 1333756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerStack.NativeMethodInfoPtr_Pop_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600408B RID: 16523 RVA: 0x0015F988 File Offset: 0x0015DB88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333760, XrefRangeEnd = 1333766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncreaseCapacity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerStack.NativeMethodInfoPtr_IncreaseCapacity_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600408C RID: 16524 RVA: 0x0015F9CC File Offset: 0x0015DBCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333766, RefRangeEnd = 1333767, XrefRangeStart = 1333766, XrefRangeEnd = 1333766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Peek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerStack.NativeMethodInfoPtr_Peek_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x0015FA24 File Offset: 0x0015DC24
		[CallerCount(0)]
		public unsafe Object PeekPeek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerStack.NativeMethodInfoPtr_PeekPeek_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x0015FA7C File Offset: 0x0015DC7C
		[CallerCount(0)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerStack.NativeMethodInfoPtr_IsEmpty_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600408F RID: 16527 RVA: 0x0015FACC File Offset: 0x0015DCCC
		// Note: this type is marked as 'beforefieldinit'.
		static SerStack()
		{
			Il2CppClassPointerStore<SerStack>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "SerStack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerStack>.NativeClassPtr);
			SerStack.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerStack>.NativeClassPtr, "objects");
			SerStack.NativeFieldInfoPtr_stackId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerStack>.NativeClassPtr, "stackId");
			SerStack.NativeFieldInfoPtr_top = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerStack>.NativeClassPtr, "top");
			SerStack.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerStack>.NativeClassPtr, 100671952);
			SerStack.NativeMethodInfoPtr_Push_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerStack>.NativeClassPtr, 100671953);
			SerStack.NativeMethodInfoPtr_Pop_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerStack>.NativeClassPtr, 100671954);
			SerStack.NativeMethodInfoPtr_IncreaseCapacity_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerStack>.NativeClassPtr, 100671955);
			SerStack.NativeMethodInfoPtr_Peek_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerStack>.NativeClassPtr, 100671956);
			SerStack.NativeMethodInfoPtr_PeekPeek_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerStack>.NativeClassPtr, 100671957);
			SerStack.NativeMethodInfoPtr_IsEmpty_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerStack>.NativeClassPtr, 100671958);
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x0000215C File Offset: 0x0000035C
		public SerStack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06004091 RID: 16529 RVA: 0x0015FBC4 File Offset: 0x0015DDC4
		// (set) Token: 0x06004092 RID: 16530 RVA: 0x0015FBF8 File Offset: 0x0015DDF8
		public unsafe Il2CppReferenceArray<Object> objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerStack.NativeFieldInfoPtr_objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerStack.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06004093 RID: 16531 RVA: 0x0015FC20 File Offset: 0x0015DE20
		// (set) Token: 0x06004094 RID: 16532 RVA: 0x0015FC49 File Offset: 0x0015DE49
		public unsafe string stackId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerStack.NativeFieldInfoPtr_stackId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerStack.NativeFieldInfoPtr_stackId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06004095 RID: 16533 RVA: 0x0015FC70 File Offset: 0x0015DE70
		// (set) Token: 0x06004096 RID: 16534 RVA: 0x0015FC98 File Offset: 0x0015DE98
		public unsafe int top
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerStack.NativeFieldInfoPtr_top);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerStack.NativeFieldInfoPtr_top)) = value;
			}
		}

		// Token: 0x04003618 RID: 13848
		private static readonly IntPtr NativeFieldInfoPtr_objects;

		// Token: 0x04003619 RID: 13849
		private static readonly IntPtr NativeFieldInfoPtr_stackId;

		// Token: 0x0400361A RID: 13850
		private static readonly IntPtr NativeFieldInfoPtr_top;

		// Token: 0x0400361B RID: 13851
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x0400361C RID: 13852
		private static readonly IntPtr NativeMethodInfoPtr_Push_Internal_Void_Object_0;

		// Token: 0x0400361D RID: 13853
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Internal_Object_0;

		// Token: 0x0400361E RID: 13854
		private static readonly IntPtr NativeMethodInfoPtr_IncreaseCapacity_Internal_Void_0;

		// Token: 0x0400361F RID: 13855
		private static readonly IntPtr NativeMethodInfoPtr_Peek_Internal_Object_0;

		// Token: 0x04003620 RID: 13856
		private static readonly IntPtr NativeMethodInfoPtr_PeekPeek_Internal_Object_0;

		// Token: 0x04003621 RID: 13857
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Internal_Boolean_0;
	}
}
