using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000642 RID: 1602
	[Serializable]
	public class StrongNameKeyPair : Object
	{
		// Token: 0x06004B26 RID: 19238 RVA: 0x00196F64 File Offset: 0x00195164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344490, XrefRangeEnd = 1344530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StrongNameKeyPair(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StrongNameKeyPair.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004B27 RID: 19239 RVA: 0x00196FE4 File Offset: 0x001951E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344530, XrefRangeEnd = 1344550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StrongNameKeyPair.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004B28 RID: 19240 RVA: 0x0019705C File Offset: 0x0019525C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StrongNameKeyPair.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004B29 RID: 19241 RVA: 0x001970B8 File Offset: 0x001952B8
		// Note: this type is marked as 'beforefieldinit'.
		static StrongNameKeyPair()
		{
			Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "StrongNameKeyPair");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr);
			StrongNameKeyPair.NativeFieldInfoPtr__publicKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr, "_publicKey");
			StrongNameKeyPair.NativeFieldInfoPtr__keyPairContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr, "_keyPairContainer");
			StrongNameKeyPair.NativeFieldInfoPtr__keyPairExported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr, "_keyPairExported");
			StrongNameKeyPair.NativeFieldInfoPtr__keyPairArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr, "_keyPairArray");
			StrongNameKeyPair.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr, 100673369);
			StrongNameKeyPair.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr, 100673370);
			StrongNameKeyPair.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StrongNameKeyPair>.NativeClassPtr, 100673371);
		}

		// Token: 0x06004B2A RID: 19242 RVA: 0x0000215C File Offset: 0x0000035C
		public StrongNameKeyPair(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06004B2B RID: 19243 RVA: 0x00197174 File Offset: 0x00195374
		// (set) Token: 0x06004B2C RID: 19244 RVA: 0x001971A8 File Offset: 0x001953A8
		public unsafe Il2CppStructArray<byte> _publicKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__publicKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__publicKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06004B2D RID: 19245 RVA: 0x001971D0 File Offset: 0x001953D0
		// (set) Token: 0x06004B2E RID: 19246 RVA: 0x001971F9 File Offset: 0x001953F9
		public unsafe string _keyPairContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__keyPairContainer);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__keyPairContainer), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06004B2F RID: 19247 RVA: 0x00197220 File Offset: 0x00195420
		// (set) Token: 0x06004B30 RID: 19248 RVA: 0x00197248 File Offset: 0x00195448
		public unsafe bool _keyPairExported
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__keyPairExported);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__keyPairExported)) = value;
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06004B31 RID: 19249 RVA: 0x0019726C File Offset: 0x0019546C
		// (set) Token: 0x06004B32 RID: 19250 RVA: 0x001972A0 File Offset: 0x001954A0
		public unsafe Il2CppStructArray<byte> _keyPairArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__keyPairArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StrongNameKeyPair.NativeFieldInfoPtr__keyPairArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F1D RID: 16157
		private static readonly IntPtr NativeFieldInfoPtr__publicKey;

		// Token: 0x04003F1E RID: 16158
		private static readonly IntPtr NativeFieldInfoPtr__keyPairContainer;

		// Token: 0x04003F1F RID: 16159
		private static readonly IntPtr NativeFieldInfoPtr__keyPairExported;

		// Token: 0x04003F20 RID: 16160
		private static readonly IntPtr NativeFieldInfoPtr__keyPairArray;

		// Token: 0x04003F21 RID: 16161
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003F22 RID: 16162
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003F23 RID: 16163
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;
	}
}
