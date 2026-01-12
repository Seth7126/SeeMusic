using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x02000013 RID: 19
	public sealed class InputFeatureUsage : ValueType
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002D09 File Offset: 0x00000F09
		public unsafe string name
		{
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputFeatureUsage.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002A08 File Offset: 0x00000C08
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002D13 File Offset: 0x00000F13
		public unsafe InputFeatureType internalType
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputFeatureUsage.NativeMethodInfoPtr_get_internalType_Internal_get_InputFeatureType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_InternalType = value;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002A60 File Offset: 0x00000C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172083, XrefRangeEnd = 1172087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputFeatureUsage.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002ACC File Offset: 0x00000CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172087, XrefRangeEnd = 1172088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(InputFeatureUsage other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputFeatureUsage.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_InputFeatureUsage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002B40 File Offset: 0x00000D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172088, XrefRangeEnd = 1172089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputFeatureUsage.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002B98 File Offset: 0x00000D98
		// Note: this type is marked as 'beforefieldinit'.
		static InputFeatureUsage()
		{
			Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "InputFeatureUsage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr);
			InputFeatureUsage.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr, "m_Name");
			InputFeatureUsage.NativeFieldInfoPtr_m_InternalType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr, "m_InternalType");
			InputFeatureUsage.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr, 100663304);
			InputFeatureUsage.NativeMethodInfoPtr_get_internalType_Internal_get_InputFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr, 100663305);
			InputFeatureUsage.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr, 100663306);
			InputFeatureUsage.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_InputFeatureUsage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr, 100663307);
			InputFeatureUsage.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr, 100663308);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002C54 File Offset: 0x00000E54
		public InputFeatureUsage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002C5D File Offset: 0x00000E5D
		public InputFeatureUsage()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputFeatureUsage>.NativeClassPtr))
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002C70 File Offset: 0x00000E70
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002C99 File Offset: 0x00000E99
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputFeatureUsage.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputFeatureUsage.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002CC0 File Offset: 0x00000EC0
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002CE8 File Offset: 0x00000EE8
		public unsafe InputFeatureType m_InternalType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputFeatureUsage.NativeFieldInfoPtr_m_InternalType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputFeatureUsage.NativeFieldInfoPtr_m_InternalType)) = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002D20 File Offset: 0x00000F20
		public Type type
		{
			get
			{
				Type type;
				switch (this.m_InternalType)
				{
				case InputFeatureType.Custom:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Il2CppStructArray<byte>>());
					break;
				case InputFeatureType.Binary:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<bool>());
					break;
				case InputFeatureType.DiscreteStates:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<uint>());
					break;
				case InputFeatureType.Axis1D:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<float>());
					break;
				case InputFeatureType.Axis2D:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Vector2>());
					break;
				case InputFeatureType.Axis3D:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Vector3>());
					break;
				case InputFeatureType.Rotation:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Quaternion>());
					break;
				case InputFeatureType.Hand:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Hand>());
					break;
				case InputFeatureType.Bone:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Bone>());
					break;
				case InputFeatureType.Eyes:
					type = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Eyes>());
					break;
				default:
					throw new InvalidCastException("No valid managed type for unknown native type.");
				}
				return type;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002DFC File Offset: 0x00000FFC
		public static bool operator ==(InputFeatureUsage a, InputFeatureUsage b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002E18 File Offset: 0x00001018
		public static bool operator !=(InputFeatureUsage a, InputFeatureUsage b)
		{
			return !(a == b);
		}

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalType;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_get_internalType_Internal_get_InputFeatureType_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_InputFeatureUsage_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
